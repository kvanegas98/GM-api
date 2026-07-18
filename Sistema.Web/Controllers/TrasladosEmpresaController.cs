using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Sistema.Datos;
using Sistema.Entidades.Almacen;
using Sistema.Entidades.Zona;
using Sistema.Web.Models.Almacen.TrasladoEmpresa;

namespace Sistema.Web.Controllers
{
    [Authorize(Roles = "Administrador,Almacenero")]
    [Route("api/[controller]")]
    [ApiController]
    public class TrasladosEmpresaController : ControllerBase
    {
        private readonly DbContextSistema _context;
        private readonly DbContextZona _zonaContext;
        private readonly IConfiguration _configuration;

        public TrasladosEmpresaController(DbContextSistema context, DbContextZona zonaContext, IConfiguration configuration)
        {
            _context = context;
            _zonaContext = zonaContext;
            _configuration = configuration;
        }

        // Numero correlativo atomico via SEQUENCE de SQL Server
        private async Task<string> GenerarNumeroTraslado()
        {
            var conn = (SqlConnection)_context.Database.GetDbConnection();
            var wasOpen = conn.State == System.Data.ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync();
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT NEXT VALUE FOR seq_numero_traslado";
                    var val = (int)await cmd.ExecuteScalarAsync();
                    return $"GZ-{val:D6}";
                }
            }
            finally
            {
                if (!wasOpen) conn.Close();
            }
        }

        // Busca el producto en Zona por ID, codigo o nombre. Si no existe lo crea.
        // Siempre sincroniza precio_venta, precio_compra y descripcion.
        private async Task<ZonaProducto> BuscarOCrearProductoZona(Articulo art)
        {
            ZonaProducto producto = null;

            // 1. Vinculo directo por ID — solo si el producto sigue activo en Zona
            if (art.zona_producto_id.HasValue)
                producto = await _zonaContext.Productos
                    .Include(p => p.Categoria)
                    .FirstOrDefaultAsync(p => p.Id == art.zona_producto_id.Value && p.IsAvailable);

            // 2. Buscar por codigo → SKU (solo activos), validar compatibilidad de nombre
            if (producto == null && !string.IsNullOrWhiteSpace(art.codigo))
            {
                var candidato = await _zonaContext.Productos
                    .Include(p => p.Categoria)
                    .FirstOrDefaultAsync(p => p.SKU == art.codigo.Trim() && p.IsAvailable);

                if (candidato != null)
                {
                    string normGema = art.nombre.Replace(" ", "").ToUpperInvariant();
                    string normZona = candidato.Nombre.Replace(" ", "").ToUpperInvariant();
                    bool compatibles = normGema == normZona
                        || normGema.Contains(normZona)
                        || normZona.Contains(normGema);

                    if (compatibles)
                        producto = candidato;
                }
            }

            // 3. Fallback: nombre exacto normalizado (solo activos)
            if (producto == null)
                producto = await _zonaContext.Productos
                    .Include(p => p.Categoria)
                    .FirstOrDefaultAsync(p => p.Nombre.Trim() == art.nombre.Trim() && p.IsAvailable);

            string desc = art.descripcion?.Substring(0, Math.Min(art.descripcion?.Length ?? 0, 256));
            string catNombreArt = (art.categoria?.nombre ?? "General").Trim();
            if (catNombreArt.Length > 200) catNombreArt = catNombreArt.Substring(0, 200);

            if (producto != null)
            {
                producto.Precio = art.precio_venta;
                producto.PrecioCompra = art.precio_compra;
                producto.Descripcion = desc;

                // Sincronizar categoria si cambio
                if (producto.Categoria == null || producto.Categoria.Nombre.Trim() != catNombreArt)
                {
                    var catZonaSync = await _zonaContext.Categorias.FirstOrDefaultAsync(c => c.Nombre.Trim() == catNombreArt);
                    if (catZonaSync == null)
                    {
                        catZonaSync = new ZonaCategoria { Nombre = catNombreArt };
                        _zonaContext.Categorias.Add(catZonaSync);
                        await _zonaContext.SaveChangesAsync();
                    }
                    producto.CategoriaId = catZonaSync.Id;
                }

                await _zonaContext.SaveChangesAsync();
                return producto;
            }

            // 4. Crear producto nuevo en Zona
            var catZona = await _zonaContext.Categorias.FirstOrDefaultAsync(c => c.Nombre.Trim() == catNombreArt);
            if (catZona == null)
            {
                catZona = new ZonaCategoria { Nombre = catNombreArt };
                _zonaContext.Categorias.Add(catZona);
                await _zonaContext.SaveChangesAsync();
            }

            // Si el codigo ya esta en uso por otro producto en Zona (codigo repetido en Gema),
            // usar codigo-idarticulo para garantizar unicidad del SKU
            string skuBase = !string.IsNullOrWhiteSpace(art.codigo) ? art.codigo.Trim() : $"GM-{art.idarticulo}";
            bool skuOcupado = await _zonaContext.Productos.AnyAsync(p => p.SKU == skuBase);
            string sku = skuOcupado ? $"{skuBase}-{art.idarticulo}" : skuBase;

            producto = new ZonaProducto
            {
                Nombre = art.nombre.Trim(),
                Descripcion = desc,
                Precio = art.precio_venta,
                PrecioCompra = art.precio_compra,
                CategoriaId = catZona.Id,
                SKU = sku,
                IsAvailable = true,
                Stock = 0
                // CreatedAt: ValueGeneratedOnAdd — NO asignar
            };
            _zonaContext.Productos.Add(producto);
            await _zonaContext.SaveChangesAsync();

            return producto;
        }

        // Intenta restaurar stock en Zona para todas las lineas; silencia errores
        private async Task RestaurarStockZona(List<(int idProducto, int cantidad)> lineas)
        {
            foreach (var (idProducto, cantidad) in lineas)
            {
                try
                {
                    await _zonaContext.Database.ExecuteSqlCommandAsync(
                        "EXEC sp_zona_sumar_stock @IdProducto, @Cantidad",
                        new SqlParameter("@IdProducto", SqlDbType.Int) { Value = idProducto },
                        new SqlParameter("@Cantidad", cantidad));
                }
                catch { }
            }
        }

        // ---------------------------------------------------------------
        // POST api/trasladosempresa/saliente
        // Gema descuenta stock de una sucursal; Zona suma stock global
        // Soporta multiples articulos por traslado
        // ---------------------------------------------------------------
        [HttpPost("[action]")]
        public async Task<IActionResult> Saliente([FromBody] SalienteViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (model.articulos == null || !model.articulos.Any())
                return BadRequest("Debe incluir al menos un artículo.");

            var sucursal = await _context.Sucursal.FirstOrDefaultAsync(s => s.idSucursal == model.sucursalOrigenId);
            if (sucursal == null) return BadRequest("La sucursal de origen no existe.");

            var ids = model.articulos.Select(a => a.idarticulo).Distinct().ToList();
            var articulos = await _context.Articulos
                .Include(a => a.categoria)
                .Where(a => ids.Contains(a.idarticulo) && a.condicion)
                .ToListAsync();

            var faltantes = ids.Except(articulos.Select(a => a.idarticulo)).ToList();
            if (faltantes.Any())
                return BadRequest($"Los siguientes artículos no existen o están inactivos: {string.Join(", ", faltantes)}");

            Guid transferId = Guid.NewGuid();
            string numeroTraslado = await GenerarNumeroTraslado();
            DateTime ahora = DateTime.Now;
            string nombreUsuario = User.FindFirst("nombre")?.Value?.Trim() ?? User.Identity?.Name;

            // PASO 1: Gema — deducir stock y registrar header + lineas
            using (IDbContextTransaction tx = _context.Database.BeginTransaction())
            {
                try
                {
                    _context.TrasladosEmpresa.Add(new TrasladoEmpresa
                    {
                        transfer_id = transferId,
                        numero_traslado = numeroTraslado,
                        rol = "saliente",
                        sistema_contraparte = "ZONA",
                        sucursal_id = model.sucursalOrigenId,
                        sucursal_nombre = sucursal.nombre,
                        descripcion = model.descripcion,
                        estado = "EnProceso",
                        intentos = 0,
                        nombre_usuario = nombreUsuario,
                        creado_en = ahora,
                        actualizado_en = ahora
                    });
                    await _context.SaveChangesAsync();

                    foreach (var linea in model.articulos)
                    {
                        var art = articulos.First(a => a.idarticulo == linea.idarticulo);
                        var exitoParam = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                        await _context.Database.ExecuteSqlCommandAsync(
                            "EXEC sp_gema_restar_stock @IdSucursal, @IdArticulo, @Cantidad, @Exito OUTPUT",
                            new SqlParameter("@IdSucursal", SqlDbType.Int) { Value = model.sucursalOrigenId },
                            new SqlParameter("@IdArticulo", SqlDbType.Int) { Value = linea.idarticulo },
                            new SqlParameter("@Cantidad", linea.cantidad),
                            exitoParam);

                        if (!(bool)exitoParam.Value)
                        {
                            tx.Rollback();
                            return BadRequest($"Stock insuficiente para '{art.nombre}' en la sucursal de origen.");
                        }

                        _context.TrasladoEmpresaDetalles.Add(new TrasladoEmpresaDetalle
                        {
                            transfer_id = transferId,
                            idarticulo = linea.idarticulo,
                            nombre_producto = art.nombre,
                            cantidad = linea.cantidad,
                            precio_venta = art.precio_venta,
                            estado_linea = "Pendiente"
                        });
                    }

                    _context.TrasladoEmpresaLogs.Add(new TrasladoEmpresaLog
                    {
                        transfer_id = transferId,
                        evento = "iniciado",
                        detalle = $"Stock restado de '{sucursal.nombre}'. {model.articulos.Count} artículo(s).",
                        creado_en = ahora
                    });
                    await _context.SaveChangesAsync();
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    return BadRequest("Error al registrar el traslado: " + ex.Message);
                }
            }

            // PASO 2: Zona — sumar stock y registrar
            var detalles = await _context.TrasladoEmpresaDetalles
                .Where(d => d.transfer_id == transferId)
                .ToListAsync();

            bool zonaOk = true;
            string zonaError = null;

            try
            {
                using (IDbContextTransaction zonaTransaction = _zonaContext.Database.BeginTransaction())
                {
                    try
                    {
                        _zonaContext.TrasladosEmpresa.Add(new ZonaTrasladoEmpresa
                        {
                            transfer_id = transferId,
                            numero_traslado = numeroTraslado,
                            rol = "entrante",
                            sistema_contraparte = "GEMA",
                            sucursal_origen_nombre = sucursal.nombre,
                            descripcion = model.descripcion,
                            estado = "EnProceso",
                            intentos = 0,
                            creado_en = DateTime.Now,
                            actualizado_en = DateTime.Now
                        });
                        await _zonaContext.SaveChangesAsync();

                        foreach (var linea in model.articulos)
                        {
                            var art = articulos.First(a => a.idarticulo == linea.idarticulo);
                            var detalle = detalles.First(d => d.idarticulo == linea.idarticulo);

                            var producto = await BuscarOCrearProductoZona(art);

                            detalle.id_producto_zona = producto.Id;
                            detalle.estado_linea = "Ok";
                            if (!art.zona_producto_id.HasValue || art.zona_producto_id != producto.Id)
                                art.zona_producto_id = producto.Id;

                            await _zonaContext.Database.ExecuteSqlCommandAsync(
                                "EXEC sp_zona_sumar_stock @IdProducto, @Cantidad",
                                new SqlParameter("@IdProducto", SqlDbType.Int) { Value = producto.Id },
                                new SqlParameter("@Cantidad", linea.cantidad));

                            _zonaContext.TrasladoEmpresaDetalles.Add(new ZonaTrasladoEmpresaDetalle
                            {
                                transfer_id = transferId,
                                id_producto = producto.Id,
                                nombre_producto = producto.Nombre,
                                cantidad = linea.cantidad,
                                precio = art.precio_venta,
                                estado_linea = "Ok"
                            });
                        }

                        var zonaHeader = await _zonaContext.TrasladosEmpresa.FindAsync(transferId);
                        if (zonaHeader != null) { zonaHeader.estado = "Completado"; zonaHeader.actualizado_en = DateTime.Now; }

                        _zonaContext.TrasladoEmpresaLogs.Add(new ZonaTrasladoEmpresaLog
                        {
                            transfer_id = transferId,
                            evento = "completado",
                            detalle = $"Stock recibido de Gema Moda. {model.articulos.Count} artículo(s).",
                            creado_en = DateTime.Now
                        });
                        await _zonaContext.SaveChangesAsync();
                        zonaTransaction.Commit();
                    }
                    catch { zonaTransaction.Rollback(); throw; }
                }
            }
            catch (Exception ex)
            {
                zonaOk = false;
                zonaError = ex.Message;
            }

            // PASO 3: Actualizar Gema con resultado final
            var header = await _context.TrasladosEmpresa.FindAsync(transferId);
            if (header != null)
            {
                header.estado = zonaOk ? "Completado" : "Error";
                header.actualizado_en = DateTime.Now;
                if (!zonaOk) { header.ultimo_error = zonaError; header.proximo_intento = DateTime.Now.AddMinutes(5); }
            }
            foreach (var d in detalles.Where(d => d.estado_linea == "Pendiente"))
                d.estado_linea = zonaOk ? "Ok" : "Error";

            _context.TrasladoEmpresaLogs.Add(new TrasladoEmpresaLog
            {
                transfer_id = transferId,
                evento = zonaOk ? "completado" : "zona_error",
                detalle = zonaOk ? "Traslado completado en ambos sistemas." : zonaError,
                creado_en = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return zonaOk
                ? Ok(new { transferId, numeroTraslado, estado = "Completado" })
                : Ok(new { transferId, estado = "Error", mensaje = "Traslado registrado en Gema. El sistema reintentará la escritura en Zona automáticamente." });
        }

        // ---------------------------------------------------------------
        // POST api/trasladosempresa/entrante
        // Zona descuenta stock global; Gema suma stock en sucursal destino
        // Soporta multiples productos por traslado
        // Acepta JWT (Administrador/Almacenero) o X-Api-Key de Zona Jeans (S2S)
        // ---------------------------------------------------------------
        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> Entrante([FromBody] EntranteViewModel model)
        {
            var apiKey = Request.Headers["X-Api-Key"].FirstOrDefault();
            var expectedKey = _configuration["ApiKeys:ZonaJeans"];
            bool apiKeyValida = !string.IsNullOrEmpty(apiKey)
                && !string.IsNullOrEmpty(expectedKey)
                && apiKey == expectedKey;
            bool jwtValido = User.Identity.IsAuthenticated
                && (User.IsInRole("Administrador") || User.IsInRole("Almacenero"));

            if (!apiKeyValida && !jwtValido)
                return StatusCode(401, new { message = "Autenticación requerida: JWT con rol válido o X-Api-Key de Zona Jeans." });

            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (model.productos == null || !model.productos.Any())
                return BadRequest("Debe incluir al menos un producto.");

            var sucursalDestino = await _context.Sucursal.FirstOrDefaultAsync(s => s.idSucursal == model.sucursalDestinoId);
            if (sucursalDestino == null) return BadRequest("La sucursal de destino no existe.");

            var idProductos = model.productos.Select(p => p.idProductoZona).Distinct().ToList();
            var productos = await _zonaContext.Productos
                .Include(p => p.Categoria)
                .Where(p => idProductos.Contains(p.Id) && p.IsAvailable)
                .ToListAsync();

            var faltantes = idProductos.Except(productos.Select(p => p.Id)).ToList();
            if (faltantes.Any())
                return BadRequest($"Los siguientes productos de Zona no existen o están inactivos: {string.Join(", ", faltantes)}");

            Guid transferId = Guid.NewGuid();
            string numeroTraslado = await GenerarNumeroTraslado();
            DateTime ahora = DateTime.Now;
            string nombreUsuarioEntrante = jwtValido
                ? (User.FindFirst("nombre")?.Value?.Trim() ?? User.Identity?.Name)
                : (model.nombre_usuario?.Trim());

            // Separar lineas con excepcion (nombre > 100 chars) de las normales
            var lineasNormales = model.productos.Where(p =>
            {
                var prod = productos.First(x => x.Id == p.idProductoZona);
                return prod.Nombre.Length <= 100;
            }).ToList();

            var lineasExcepcion = model.productos.Where(p =>
            {
                var prod = productos.First(x => x.Id == p.idProductoZona);
                return prod.Nombre.Length > 100;
            }).ToList();

            // PASO 1: Zona — deducir stock atomicamente para todas las lineas
            var deduccionesZona = new List<(int idProducto, int cantidad)>();

            using (IDbContextTransaction zonaTransaction = _zonaContext.Database.BeginTransaction())
            {
                try
                {
                    _zonaContext.TrasladosEmpresa.Add(new ZonaTrasladoEmpresa
                    {
                        transfer_id = transferId,
                        numero_traslado = numeroTraslado,
                        rol = "saliente",
                        sistema_contraparte = "GEMA",
                        estado = "EnProceso",
                        intentos = 0,
                        nombre_usuario = nombreUsuarioEntrante,
                        creado_en = ahora,
                        actualizado_en = ahora
                    });
                    await _zonaContext.SaveChangesAsync();

                    foreach (var linea in model.productos)
                    {
                        var prod = productos.First(p => p.Id == linea.idProductoZona);
                        var exitoParam = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                        await _zonaContext.Database.ExecuteSqlCommandAsync(
                            "EXEC sp_zona_restar_stock @IdProducto, @Cantidad, @Exito OUTPUT",
                            new SqlParameter("@IdProducto", SqlDbType.Int) { Value = linea.idProductoZona },
                            new SqlParameter("@Cantidad", linea.cantidad),
                            exitoParam);

                        if (!(bool)exitoParam.Value)
                        {
                            zonaTransaction.Rollback();
                            return BadRequest($"Stock insuficiente en Zona Jeans para '{prod.Nombre}'.");
                        }

                        deduccionesZona.Add((linea.idProductoZona, linea.cantidad));

                        _zonaContext.TrasladoEmpresaDetalles.Add(new ZonaTrasladoEmpresaDetalle
                        {
                            transfer_id = transferId,
                            id_producto = linea.idProductoZona,
                            nombre_producto = prod.Nombre,
                            cantidad = linea.cantidad,
                            precio = prod.Precio,
                            estado_linea = "Ok"
                        });
                    }

                    _zonaContext.TrasladoEmpresaLogs.Add(new ZonaTrasladoEmpresaLog
                    {
                        transfer_id = transferId,
                        evento = "iniciado",
                        detalle = $"Stock restado en Zona. {model.productos.Count} producto(s).",
                        creado_en = ahora
                    });
                    await _zonaContext.SaveChangesAsync();
                    zonaTransaction.Commit();
                }
                catch (Exception ex)
                {
                    zonaTransaction.Rollback();
                    return BadRequest("Error al procesar stock en Zona Jeans: " + ex.Message);
                }
            }

            // PASO 2: Gema — sumar stock y registrar
            bool gemaOk = true;
            string gemaError = null;

            using (IDbContextTransaction gemaTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    bool tieneExcepciones = lineasExcepcion.Any();

                    _context.TrasladosEmpresa.Add(new TrasladoEmpresa
                    {
                        transfer_id = transferId,
                        numero_traslado = numeroTraslado,
                        rol = "entrante",
                        sistema_contraparte = "ZONA",
                        sucursal_id = model.sucursalDestinoId,
                        sucursal_nombre = sucursalDestino.nombre,
                        estado = tieneExcepciones ? "Excepcion" : "EnProceso",
                        intentos = 0,
                        nombre_usuario = nombreUsuarioEntrante,
                        creado_en = ahora,
                        actualizado_en = ahora
                    });
                    await _context.SaveChangesAsync();

                    // Registrar excepciones (nombres largos — requieren resolucion manual)
                    foreach (var linea in lineasExcepcion)
                    {
                        var prod = productos.First(p => p.Id == linea.idProductoZona);
                        _context.TrasladoEmpresaExcepciones.Add(new TrasladoEmpresaExcepcion
                        {
                            transfer_id = transferId,
                            nombre_producto = prod.Nombre,
                            motivo = "nombre_excede_100_chars",
                            estado = "pendiente",
                            creado_en = ahora
                        });
                        _context.TrasladoEmpresaDetalles.Add(new TrasladoEmpresaDetalle
                        {
                            transfer_id = transferId,
                            id_producto_zona = linea.idProductoZona,
                            nombre_producto = prod.Nombre,
                            cantidad = linea.cantidad,
                            precio_venta = prod.Precio,
                            estado_linea = "Error"
                        });
                    }

                    // Procesar lineas normales
                    foreach (var linea in lineasNormales)
                    {
                        var prod = productos.First(p => p.Id == linea.idProductoZona);
                        string nombreNorm = prod.Nombre.Trim();

                        var articuloGema = await _context.Articulos
                            .FirstOrDefaultAsync(a => a.zona_producto_id == linea.idProductoZona)
                            ?? await _context.Articulos.FirstOrDefaultAsync(a => a.nombre.Trim() == nombreNorm);

                        if (articuloGema == null)
                        {
                            string catNombre = (prod.Categoria?.Nombre ?? "General").Trim();
                            if (catNombre.Length > 50) catNombre = catNombre.Substring(0, 50);
                            var catGema = await _context.Categorias.FirstOrDefaultAsync(c => c.nombre.Trim() == catNombre);
                            if (catGema == null)
                            {
                                catGema = new Categoria { nombre = catNombre, condicion = true };
                                _context.Categorias.Add(catGema);
                                await _context.SaveChangesAsync();
                            }

                            string desc = prod.Descripcion?.Substring(0, Math.Min(prod.Descripcion?.Length ?? 0, 256));
                            articuloGema = new Articulo
                            {
                                idcategoria = catGema.idcategoria,
                                nombre = prod.Nombre.Trim(),
                                precio_venta = prod.Precio,
                                precio_compra = prod.PrecioCompra ?? prod.Precio,
                                descripcion = desc,
                                condicion = true,
                                zona_producto_id = prod.Id,
                                fecha_hora = ahora
                            };
                            _context.Articulos.Add(articuloGema);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            articuloGema.precio_venta = prod.Precio;
                            if (prod.PrecioCompra.HasValue) articuloGema.precio_compra = prod.PrecioCompra.Value;
                            articuloGema.descripcion = prod.Descripcion?.Substring(0, Math.Min(prod.Descripcion?.Length ?? 0, 256));
                            if (!articuloGema.zona_producto_id.HasValue) articuloGema.zona_producto_id = prod.Id;
                            await _context.SaveChangesAsync();
                        }

                        await _context.Database.ExecuteSqlCommandAsync(
                            "EXEC sp_gema_sumar_stock @IdSucursal, @IdArticulo, @Cantidad",
                            new SqlParameter("@IdSucursal", SqlDbType.Int) { Value = model.sucursalDestinoId },
                            new SqlParameter("@IdArticulo", SqlDbType.Int) { Value = articuloGema.idarticulo },
                            new SqlParameter("@Cantidad", linea.cantidad));

                        _context.TrasladoEmpresaDetalles.Add(new TrasladoEmpresaDetalle
                        {
                            transfer_id = transferId,
                            idarticulo = articuloGema.idarticulo,
                            id_producto_zona = linea.idProductoZona,
                            nombre_producto = prod.Nombre,
                            cantidad = linea.cantidad,
                            precio_venta = prod.Precio,
                            estado_linea = "Ok"
                        });
                    }

                    bool todosCompletados = !lineasExcepcion.Any();
                    var header = await _context.TrasladosEmpresa.FindAsync(transferId);
                    if (header != null) { header.estado = todosCompletados ? "Completado" : "Excepcion"; header.actualizado_en = DateTime.Now; }

                    _context.TrasladoEmpresaLogs.Add(new TrasladoEmpresaLog
                    {
                        transfer_id = transferId,
                        evento = todosCompletados ? "completado" : "excepcion",
                        detalle = todosCompletados
                            ? $"Traslado completado. {lineasNormales.Count} artículo(s) recibidos en '{sucursalDestino.nombre}'."
                            : $"{lineasNormales.Count} artículo(s) procesados. {lineasExcepcion.Count} requieren resolución manual.",
                        creado_en = DateTime.Now
                    });
                    await _context.SaveChangesAsync();
                    gemaTransaction.Commit();

                    // Auditar cierre en Zona
                    try
                    {
                        var zonaHeader = await _zonaContext.TrasladosEmpresa.FindAsync(transferId);
                        if (zonaHeader != null) { zonaHeader.estado = "Completado"; zonaHeader.actualizado_en = DateTime.Now; }
                        _zonaContext.TrasladoEmpresaLogs.Add(new ZonaTrasladoEmpresaLog
                        {
                            transfer_id = transferId,
                            evento = "completado",
                            detalle = $"Entregado a sucursal '{sucursalDestino.nombre}' de Gema Moda.",
                            creado_en = DateTime.Now
                        });
                        await _zonaContext.SaveChangesAsync();
                    }
                    catch { /* Solo auditoria */ }

                    if (lineasExcepcion.Any())
                        return Ok(new { transferId, numeroTraslado, estado = "Excepcion", mensaje = $"{lineasExcepcion.Count} producto(s) requieren resolución manual en la bandeja de excepciones." });

                    return Ok(new { transferId, numeroTraslado, estado = "Completado" });
                }
                catch (Exception ex)
                {
                    gemaTransaction.Rollback();
                    gemaOk = false;
                    gemaError = ex.Message;
                }
            }

            // Gema fallo: restaurar stock en Zona
            await RestaurarStockZona(deduccionesZona);
            try
            {
                var zonaHeader = await _zonaContext.TrasladosEmpresa.FindAsync(transferId);
                if (zonaHeader != null) { zonaHeader.estado = "Cancelado"; zonaHeader.actualizado_en = DateTime.Now; }
                _zonaContext.TrasladoEmpresaLogs.Add(new ZonaTrasladoEmpresaLog
                {
                    transfer_id = transferId,
                    evento = "compensado",
                    detalle = "Stock restaurado en Zona. Error al escribir en Gema: " + gemaError,
                    creado_en = DateTime.Now
                });
                await _zonaContext.SaveChangesAsync();
            }
            catch { }

            return BadRequest("Error al registrar en Gema. Stock de Zona restaurado. Detalle: " + gemaError);
        }

        // ---------------------------------------------------------------
        // GET api/trasladosempresa/trasladoszona?rol=saliente&estado=Completado
        // Accesible con JWT (Administrador/Almacenero) o X-Api-Key de Zona Jeans (S2S)
        // ---------------------------------------------------------------
        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> TrasladosZona(
            [FromQuery] string rol = null,
            [FromQuery] string estado = null,
            [FromQuery] string numero = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int porPagina = 10)
        {
            var apiKey = Request.Headers["X-Api-Key"].FirstOrDefault();
            var expectedKey = _configuration["ApiKeys:ZonaJeans"];
            bool apiKeyValida = !string.IsNullOrEmpty(apiKey)
                && !string.IsNullOrEmpty(expectedKey)
                && apiKey == expectedKey;
            bool jwtValido = User.Identity.IsAuthenticated
                && (User.IsInRole("Administrador") || User.IsInRole("Almacenero"));

            if (!apiKeyValida && !jwtValido)
                return StatusCode(401, new { message = "Autenticación requerida: JWT con rol válido o X-Api-Key de Zona Jeans." });

            if (pagina < 1) pagina = 1;
            if (porPagina < 1 || porPagina > 100) porPagina = 10;

            var query = _context.TrasladosEmpresa
                .Include(t => t.Detalles)
                .AsQueryable();

            if (!string.IsNullOrEmpty(rol))
            {
                // El filtro llega en perspectiva de Zona → invertir para buscar en BD de Gema
                var rolGema = rol == "entrante" ? "saliente" : "entrante";
                query = query.Where(t => t.rol == rolGema);
            }

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(t => t.estado == estado);

            if (!string.IsNullOrWhiteSpace(numero))
                query = query.Where(t => t.numero_traslado.Contains(numero.Trim()));

            int total = await query.CountAsync();

            var traslados = await query
                .OrderByDescending(t => t.creado_en)
                .Skip((pagina - 1) * porPagina)
                .Take(porPagina)
                .ToListAsync();

            return Ok(new
            {
                total,
                pagina,
                porPagina,
                traslados = traslados.Select(t => new
                {
                    transfer_id      = t.transfer_id,
                    numero_traslado  = t.numero_traslado,
                    rol_gema         = t.rol,
                    rol_zona         = t.rol == "saliente" ? "entrante" : "saliente",
                    sucursal_nombre  = t.sucursal_nombre,
                    descripcion      = t.descripcion,
                    estado           = t.estado,
                    intentos         = t.intentos,
                    ultimo_error     = t.ultimo_error,
                    proximo_intento  = t.proximo_intento,
                    nombre_usuario   = t.nombre_usuario,
                    cancelado_por    = t.cancelado_por,
                    creado_en        = t.creado_en,
                    actualizado_en   = t.actualizado_en,
                    detalles         = t.Detalles.Select(d => new
                    {
                        id               = d.id,
                        nombre_producto  = d.nombre_producto,
                        cantidad         = d.cantidad,
                        precio_venta     = d.precio_venta,
                        idarticulo       = d.idarticulo,
                        id_producto_zona = d.id_producto_zona,
                        estado_linea     = d.estado_linea
                    }).ToList()
                })
            });
        }

        // ---------------------------------------------------------------
        // GET api/trasladosempresa/productoszona
        // ---------------------------------------------------------------
        [HttpGet("[action]")]
        public async Task<IActionResult> ProductosZona()
        {
            var productos = await _zonaContext.Productos
                .Include(p => p.Categoria)
                .Where(p => p.IsAvailable && p.Stock > 0)
                .OrderBy(p => p.Nombre)
                .Select(p => new
                {
                    id = p.Id,
                    nombre = p.Nombre,
                    categoria = p.Categoria != null ? p.Categoria.Nombre : "Sin categoria",
                    stock = p.Stock,
                    precio = p.Precio,
                    precioCompra = p.PrecioCompra,
                    sku = p.SKU
                })
                .ToListAsync();

            return Ok(productos);
        }

        // ---------------------------------------------------------------
        // GET api/trasladosempresa/listar?numero=GZ-000001&pagina=1&porPagina=10
        // ---------------------------------------------------------------
        [HttpGet("[action]")]
        public async Task<IActionResult> Listar(
            [FromQuery] string numero = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int porPagina = 10)
        {
            if (pagina < 1) pagina = 1;
            if (porPagina < 1 || porPagina > 100) porPagina = 10;

            var query = _context.TrasladosEmpresa
                .Include(t => t.Detalles)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(numero))
                query = query.Where(t => t.numero_traslado.Contains(numero.Trim()));

            int total = await query.CountAsync();

            var traslados = await query
                .OrderByDescending(t => t.creado_en)
                .Skip((pagina - 1) * porPagina)
                .Take(porPagina)
                .ToListAsync();

            return Ok(new
            {
                total,
                pagina,
                porPagina,
                traslados = traslados.Select(t => new TrasladoEmpresaViewModel
                {
                    transfer_id     = t.transfer_id,
                    numero_traslado = t.numero_traslado,
                    rol             = t.rol,
                    sistema_contraparte = t.sistema_contraparte,
                    sucursal_id     = t.sucursal_id,
                    sucursal_nombre = t.sucursal_nombre,
                    descripcion     = t.descripcion,
                    estado          = t.estado,
                    intentos        = t.intentos,
                    ultimo_error    = t.ultimo_error,
                    proximo_intento = t.proximo_intento,
                    creado_en       = t.creado_en,
                    actualizado_en  = t.actualizado_en,
                    nombre_usuario  = t.nombre_usuario,
                    cancelado_por   = t.cancelado_por,
                    detalles        = t.Detalles?.Select(d => new DetalleLineaViewModel
                    {
                        id              = d.id,
                        idarticulo      = d.idarticulo,
                        id_producto_zona = d.id_producto_zona,
                        nombre_producto = d.nombre_producto,
                        cantidad        = d.cantidad,
                        precio_venta    = d.precio_venta,
                        estado_linea    = d.estado_linea
                    }).ToList()
                })
            });
        }

        // ---------------------------------------------------------------
        // GET api/trasladosempresa/detalle/{id}
        // ---------------------------------------------------------------
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Detalle([FromRoute] Guid id)
        {
            var t = await _context.TrasladosEmpresa
                .Include(x => x.Detalles)
                .FirstOrDefaultAsync(x => x.transfer_id == id);
            if (t == null) return NotFound();

            var logs = await _context.TrasladoEmpresaLogs
                .Where(l => l.transfer_id == id).OrderBy(l => l.creado_en).ToListAsync();
            var excepciones = await _context.TrasladoEmpresaExcepciones
                .Where(e => e.transfer_id == id).ToListAsync();

            return Ok(new TrasladoDetalleViewModel
            {
                transfer_id = t.transfer_id,
                numero_traslado = t.numero_traslado,
                rol = t.rol,
                sistema_contraparte = t.sistema_contraparte,
                sucursal_id = t.sucursal_id,
                sucursal_nombre = t.sucursal_nombre,
                descripcion = t.descripcion,
                estado = t.estado,
                intentos = t.intentos,
                ultimo_error = t.ultimo_error,
                proximo_intento = t.proximo_intento,
                nombre_usuario = t.nombre_usuario,
                cancelado_por = t.cancelado_por,
                creado_en = t.creado_en,
                actualizado_en = t.actualizado_en,
                detalles = t.Detalles?.Select(d => new DetalleLineaViewModel
                {
                    id = d.id,
                    idarticulo = d.idarticulo,
                    id_producto_zona = d.id_producto_zona,
                    nombre_producto = d.nombre_producto,
                    cantidad = d.cantidad,
                    precio_venta = d.precio_venta,
                    estado_linea = d.estado_linea
                }).ToList(),
                logs = logs.Select(l => new LogViewModel
                {
                    id = l.id, evento = l.evento, detalle = l.detalle, creado_en = l.creado_en
                }).ToList(),
                excepciones = excepciones.Select(e => new ExcepcionViewModel
                {
                    id = e.id, transfer_id = e.transfer_id, nombre_producto = e.nombre_producto,
                    motivo = e.motivo, estado = e.estado, creado_en = e.creado_en, resuelto_en = e.resuelto_en
                }).ToList()
            });
        }

        // ---------------------------------------------------------------
        // GET api/trasladosempresa/movimientosarticulo/{idarticulo}?pagina=1&porPagina=10
        // Movimientos entre empresas de un artículo específico (para modal de detalle)
        // ---------------------------------------------------------------
        [HttpGet("[action]/{idarticulo}")]
        public async Task<IActionResult> MovimientosArticulo(
            [FromRoute] int idarticulo,
            [FromQuery] int pagina = 1,
            [FromQuery] int porPagina = 10)
        {
            if (pagina < 1) pagina = 1;
            if (porPagina < 1 || porPagina > 100) porPagina = 10;

            var total = await _context.TrasladoEmpresaDetalles
                .CountAsync(d => d.idarticulo == idarticulo);

            var detalles = await _context.TrasladoEmpresaDetalles
                .Where(d => d.idarticulo == idarticulo)
                .Join(_context.TrasladosEmpresa,
                    d => d.transfer_id,
                    t => t.transfer_id,
                    (d, t) => new
                    {
                        numero_traslado   = t.numero_traslado,
                        rol               = t.rol,
                        sistema_contraparte = t.sistema_contraparte,
                        sucursal_nombre   = t.sucursal_nombre,
                        estado_traslado   = t.estado,
                        nombre_producto   = d.nombre_producto,
                        cantidad          = d.cantidad,
                        precio_venta      = d.precio_venta,
                        id_producto_zona  = d.id_producto_zona,
                        estado_linea      = d.estado_linea,
                        nombre_usuario    = t.nombre_usuario,
                        cancelado_por     = t.cancelado_por,
                        creado_en         = t.creado_en
                    })
                .OrderByDescending(x => x.creado_en)
                .Skip((pagina - 1) * porPagina)
                .Take(porPagina)
                .ToListAsync();

            return Ok(new { total, pagina, porPagina, movimientos = detalles });
        }

        // ---------------------------------------------------------------
        // POST api/trasladosempresa/anular/{id}
        // Acepta JWT (Administrador/Almacenero) o X-Api-Key de Zona Jeans (S2S)
        // ---------------------------------------------------------------
        [AllowAnonymous]
        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> Anular([FromRoute] Guid id, [FromBody] AnularViewModel model = null)
        {
            var apiKey = Request.Headers["X-Api-Key"].FirstOrDefault();
            var expectedKey = _configuration["ApiKeys:ZonaJeans"];
            bool apiKeyValida = !string.IsNullOrEmpty(apiKey)
                && !string.IsNullOrEmpty(expectedKey)
                && apiKey == expectedKey;
            bool jwtValido = User.Identity.IsAuthenticated
                && (User.IsInRole("Administrador") || User.IsInRole("Almacenero"));

            if (!apiKeyValida && !jwtValido)
                return StatusCode(401, new { message = "Autenticación requerida: JWT con rol válido o X-Api-Key de Zona Jeans." });

            string canceladoPor = jwtValido
                ? (User.FindFirst("nombre")?.Value?.Trim() ?? User.Identity?.Name)
                : (model?.cancelado_por?.Trim());

            var traslado = await _context.TrasladosEmpresa
                .Include(t => t.Detalles)
                .FirstOrDefaultAsync(t => t.transfer_id == id);
            if (traslado == null) return NotFound();

            if (traslado.estado == "Cancelado") return BadRequest("El traslado ya fue anulado.");
            if (traslado.estado == "Excepcion") return BadRequest("El traslado tiene excepciones pendientes. Resuélvelas antes de anularlo.");

            DateTime ahora = DateTime.Now;

            try
            {
                if (traslado.estado == "Completado" && traslado.rol == "saliente")
                {
                    // Restar de Zona lo que se sumó, devolver a Gema
                    foreach (var d in traslado.Detalles)
                    {
                        if (!d.id_producto_zona.HasValue || !d.idarticulo.HasValue || !traslado.sucursal_id.HasValue) continue;

                        var exitoParam = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                        await _zonaContext.Database.ExecuteSqlCommandAsync(
                            "EXEC sp_zona_restar_stock @IdProducto, @Cantidad, @Exito OUTPUT",
                            new SqlParameter("@IdProducto", SqlDbType.Int) { Value = d.id_producto_zona.Value },
                            new SqlParameter("@Cantidad", d.cantidad),
                            exitoParam);

                        if (!(bool)exitoParam.Value)
                            return BadRequest($"No se puede anular: '{d.nombre_producto}' ya no tiene suficiente stock en Zona (puede haberse vendido).");

                        await _context.Database.ExecuteSqlCommandAsync(
                            "EXEC sp_gema_sumar_stock @IdSucursal, @IdArticulo, @Cantidad",
                            new SqlParameter("@IdSucursal", SqlDbType.Int) { Value = traslado.sucursal_id.Value },
                            new SqlParameter("@IdArticulo", SqlDbType.Int) { Value = d.idarticulo.Value },
                            new SqlParameter("@Cantidad", d.cantidad));
                    }

                    var zonaTraslado = await _zonaContext.TrasladosEmpresa.FindAsync(id);
                    if (zonaTraslado != null)
                    {
                        zonaTraslado.estado = "Cancelado"; zonaTraslado.cancelado_por = canceladoPor; zonaTraslado.actualizado_en = ahora;
                        _zonaContext.TrasladoEmpresaLogs.Add(new ZonaTrasladoEmpresaLog
                        { transfer_id = id, evento = "anulado", detalle = "Anulado desde Gema Moda.", creado_en = ahora });
                        await _zonaContext.SaveChangesAsync();
                    }
                }
                else if (traslado.estado == "Completado" && traslado.rol == "entrante")
                {
                    // Restar de Gema lo que se sumó, devolver a Zona
                    foreach (var d in traslado.Detalles.Where(x => x.estado_linea == "Ok"))
                    {
                        if (!d.idarticulo.HasValue || !traslado.sucursal_id.HasValue) continue;

                        var exitoParam = new SqlParameter("@Exito", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                        await _context.Database.ExecuteSqlCommandAsync(
                            "EXEC sp_gema_restar_stock @IdSucursal, @IdArticulo, @Cantidad, @Exito OUTPUT",
                            new SqlParameter("@IdSucursal", SqlDbType.Int) { Value = traslado.sucursal_id.Value },
                            new SqlParameter("@IdArticulo", SqlDbType.Int) { Value = d.idarticulo.Value },
                            new SqlParameter("@Cantidad", d.cantidad),
                            exitoParam);

                        if (!(bool)exitoParam.Value)
                            return BadRequest($"No se puede anular: '{d.nombre_producto}' ya no tiene suficiente stock en Gema.");

                        if (d.id_producto_zona.HasValue)
                            await _zonaContext.Database.ExecuteSqlCommandAsync(
                                "EXEC sp_zona_sumar_stock @IdProducto, @Cantidad",
                                new SqlParameter("@IdProducto", SqlDbType.Int) { Value = d.id_producto_zona.Value },
                                new SqlParameter("@Cantidad", d.cantidad));
                    }

                    var zonaTraslado = await _zonaContext.TrasladosEmpresa.FindAsync(id);
                    if (zonaTraslado != null)
                    {
                        zonaTraslado.estado = "Cancelado"; zonaTraslado.cancelado_por = canceladoPor; zonaTraslado.actualizado_en = ahora;
                        _zonaContext.TrasladoEmpresaLogs.Add(new ZonaTrasladoEmpresaLog
                        { transfer_id = id, evento = "anulado", detalle = "Anulado desde Gema Moda.", creado_en = ahora });
                        await _zonaContext.SaveChangesAsync();
                    }
                }
                else if ((traslado.estado == "EnProceso" || traslado.estado == "Error") && traslado.rol == "saliente")
                {
                    // Zona nunca recibio el stock: solo restaurar Gema
                    foreach (var d in traslado.Detalles)
                    {
                        if (!d.idarticulo.HasValue || !traslado.sucursal_id.HasValue) continue;
                        await _context.Database.ExecuteSqlCommandAsync(
                            "EXEC sp_gema_sumar_stock @IdSucursal, @IdArticulo, @Cantidad",
                            new SqlParameter("@IdSucursal", SqlDbType.Int) { Value = traslado.sucursal_id.Value },
                            new SqlParameter("@IdArticulo", SqlDbType.Int) { Value = d.idarticulo.Value },
                            new SqlParameter("@Cantidad", d.cantidad));
                    }
                }

                traslado.estado = "Cancelado";
                traslado.cancelado_por = canceladoPor;
                traslado.actualizado_en = ahora;
                _context.TrasladoEmpresaLogs.Add(new TrasladoEmpresaLog
                {
                    transfer_id = id,
                    evento = "anulado",
                    detalle = $"Traslado anulado por '{canceladoPor}'. Estado previo: {traslado.estado}",
                    creado_en = ahora
                });
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest("Error al anular el traslado: " + ex.Message);
            }

            return Ok(new { transferId = id, estado = "Cancelado" });
        }

        // ---------------------------------------------------------------
        // GET api/trasladosempresa/excepciones
        // ---------------------------------------------------------------
        [HttpGet("[action]")]
        public async Task<IEnumerable<ExcepcionViewModel>> Excepciones()
        {
            var excepciones = await _context.TrasladoEmpresaExcepciones
                .Where(e => e.estado == "pendiente")
                .OrderByDescending(e => e.creado_en)
                .ToListAsync();

            return excepciones.Select(e => new ExcepcionViewModel
            {
                id = e.id, transfer_id = e.transfer_id, nombre_producto = e.nombre_producto,
                motivo = e.motivo, estado = e.estado, creado_en = e.creado_en, resuelto_en = e.resuelto_en
            });
        }

        // ---------------------------------------------------------------
        // POST api/trasladosempresa/excepciones/{id}/resolver
        // ---------------------------------------------------------------
        [HttpPost("excepciones/{id}/[action]")]
        public async Task<IActionResult> Resolver([FromRoute] long id, [FromBody] ResolverExcepcionViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var excepcion = await _context.TrasladoEmpresaExcepciones.FindAsync(id);
            if (excepcion == null) return NotFound();
            if (excepcion.estado == "resuelto") return BadRequest("Esta excepción ya fue resuelta.");

            var traslado = await _context.TrasladosEmpresa
                .Include(t => t.Detalles)
                .FirstOrDefaultAsync(t => t.transfer_id == excepcion.transfer_id);
            if (traslado == null) return NotFound("Traslado asociado no encontrado.");

            var articulo = await _context.Articulos.FindAsync(model.idarticulo);
            if (articulo == null) return BadRequest("El artículo indicado no existe.");
            if (!traslado.sucursal_id.HasValue) return BadRequest("El traslado no tiene sucursal de destino registrada.");

            // Encontrar la linea de detalle de esta excepcion
            var detalleLinea = traslado.Detalles
                .FirstOrDefault(d => d.nombre_producto == excepcion.nombre_producto && d.estado_linea == "Error");

            int cantidad = detalleLinea?.cantidad ?? 0;
            if (cantidad <= 0) return BadRequest("No se pudo determinar la cantidad a transferir.");

            DateTime ahora = DateTime.Now;

            try
            {
                await _context.Database.ExecuteSqlCommandAsync(
                    "EXEC sp_gema_sumar_stock @IdSucursal, @IdArticulo, @Cantidad",
                    new SqlParameter("@IdSucursal", SqlDbType.Int) { Value = traslado.sucursal_id.Value },
                    new SqlParameter("@IdArticulo", SqlDbType.Int) { Value = model.idarticulo },
                    new SqlParameter("@Cantidad", cantidad));

                if (!articulo.zona_producto_id.HasValue && detalleLinea?.id_producto_zona.HasValue == true)
                    articulo.zona_producto_id = detalleLinea.id_producto_zona.Value;

                if (detalleLinea != null)
                {
                    detalleLinea.idarticulo = model.idarticulo;
                    detalleLinea.estado_linea = "Ok";
                }

                excepcion.estado = "resuelto";
                excepcion.resuelto_en = ahora;

                // Si todas las lineas estan Ok, completar el traslado
                if (traslado.Detalles.All(d => d.estado_linea == "Ok"))
                {
                    traslado.estado = "Completado";
                    traslado.actualizado_en = ahora;
                }

                _context.TrasladoEmpresaLogs.Add(new TrasladoEmpresaLog
                {
                    transfer_id = traslado.transfer_id,
                    evento = "completado",
                    detalle = $"Excepción resuelta. Artículo asignado: '{articulo.nombre}'",
                    creado_en = ahora
                });
                await _context.SaveChangesAsync();

                var zonaTraslado = await _zonaContext.TrasladosEmpresa.FindAsync(traslado.transfer_id);
                if (zonaTraslado != null)
                {
                    zonaTraslado.estado = "Completado"; zonaTraslado.actualizado_en = ahora;
                    _zonaContext.TrasladoEmpresaLogs.Add(new ZonaTrasladoEmpresaLog
                    { transfer_id = traslado.transfer_id, evento = "completado", detalle = "Excepción resuelta desde Gema Moda.", creado_en = ahora });
                    await _zonaContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Error al resolver la excepción: " + ex.Message);
            }

            return Ok(new { transferId = traslado.transfer_id, estado = traslado.estado, excepcionId = id });
        }
    }
}
