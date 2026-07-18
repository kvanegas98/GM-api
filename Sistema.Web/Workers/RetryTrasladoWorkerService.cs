using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Sistema.Datos;
using Sistema.Entidades.Almacen;
using Sistema.Entidades.Zona;

namespace Sistema.Web.Workers
{
    public class RetryTrasladoWorkerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RetryTrasladoWorkerService> _logger;

        private const int MaxIntentos = 5;
        private const int IntervaloSegundos = 60;

        public RetryTrasladoWorkerService(IServiceScopeFactory scopeFactory,
            ILogger<RetryTrasladoWorkerService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            _logger.LogInformation("RetryTrasladoWorkerService iniciado.");

            while (!ct.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var gemaDb = scope.ServiceProvider.GetRequiredService<DbContextSistema>();
                        var zonaDb = scope.ServiceProvider.GetRequiredService<DbContextZona>();
                        await ProcesarReintentos(gemaDb, zonaDb, ct);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error inesperado en el ciclo de reintentos.");
                }

                await Task.Delay(TimeSpan.FromSeconds(IntervaloSegundos), ct);
            }

            _logger.LogInformation("RetryTrasladoWorkerService detenido.");
        }

        private async Task ProcesarReintentos(DbContextSistema gemaDb, DbContextZona zonaDb, CancellationToken ct)
        {
            var pendientes = await gemaDb.TrasladosEmpresa
                .Include(t => t.Detalles)
                .Where(t => t.estado == "Error"
                         && t.proximo_intento <= DateTime.Now
                         && t.intentos < MaxIntentos)
                .ToListAsync(ct);

            if (!pendientes.Any()) return;

            _logger.LogInformation("Reintentos pendientes: {count}", pendientes.Count);

            foreach (var traslado in pendientes)
            {
                if (ct.IsCancellationRequested) break;

                try
                {
                    if (traslado.rol == "saliente")
                        await ReintentarSaliente(traslado, gemaDb, zonaDb);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error procesando reintento del traslado {id}", traslado.transfer_id);
                }
            }
        }

        // Reintenta escribir en Zona las lineas que fallaron (estado_linea = Error/Pendiente)
        private async Task ReintentarSaliente(TrasladoEmpresa traslado, DbContextSistema gemaDb, DbContextZona zonaDb)
        {
            _logger.LogInformation("Reintentando saliente {id} (intento {n})", traslado.transfer_id, traslado.intentos + 1);

            var lineasPendientes = traslado.Detalles
                .Where(d => d.estado_linea == "Error" || d.estado_linea == "Pendiente")
                .ToList();

            if (!lineasPendientes.Any())
            {
                // Todas las lineas ya estan Ok; solo actualizar el header
                traslado.estado = "Completado";
                traslado.actualizado_en = DateTime.Now;
                await gemaDb.SaveChangesAsync();
                return;
            }

            try
            {
                // Verificar si ya existe el header en Zona
                var zonaHeaderExiste = await zonaDb.TrasladosEmpresa
                    .AnyAsync(t => t.transfer_id == traslado.transfer_id);

                if (!zonaHeaderExiste)
                {
                    zonaDb.TrasladosEmpresa.Add(new ZonaTrasladoEmpresa
                    {
                        transfer_id = traslado.transfer_id,
                        numero_traslado = traslado.numero_traslado,
                        rol = "entrante",
                        sistema_contraparte = "GEMA",
                        sucursal_origen_nombre = traslado.sucursal_nombre,
                        descripcion = traslado.descripcion,
                        estado = "EnProceso",
                        intentos = 0,
                        creado_en = DateTime.Now,
                        actualizado_en = DateTime.Now
                    });
                    await zonaDb.SaveChangesAsync();
                }

                foreach (var linea in lineasPendientes)
                {
                    var articulo = await gemaDb.Articulos
                        .Include(a => a.categoria)
                        .FirstOrDefaultAsync(a => a.idarticulo == linea.idarticulo);

                    if (articulo == null)
                        throw new Exception($"Artículo {linea.idarticulo} no encontrado en Gema.");

                    // Buscar o crear producto en Zona
                    ZonaProducto producto = null;

                    if (articulo.zona_producto_id.HasValue)
                        producto = await zonaDb.Productos.Include(p => p.Categoria)
                            .FirstOrDefaultAsync(p => p.Id == articulo.zona_producto_id.Value);

                    if (producto == null && !string.IsNullOrWhiteSpace(articulo.codigo))
                        producto = await zonaDb.Productos.Include(p => p.Categoria)
                            .FirstOrDefaultAsync(p => p.SKU == articulo.codigo.Trim());

                    if (producto == null)
                        producto = await zonaDb.Productos.Include(p => p.Categoria)
                            .FirstOrDefaultAsync(p => p.Nombre.Trim() == articulo.nombre.Trim());

                    string desc = articulo.descripcion?.Substring(0, Math.Min(articulo.descripcion?.Length ?? 0, 256));

                    if (producto != null)
                    {
                        producto.Precio = articulo.precio_venta;
                        producto.PrecioCompra = articulo.precio_compra;
                        producto.Descripcion = desc;
                        await zonaDb.SaveChangesAsync();
                    }
                    else
                    {
                        string catNombre = (articulo.categoria?.nombre ?? "General").Trim();
                        if (catNombre.Length > 200) catNombre = catNombre.Substring(0, 200);
                        var catZona = await zonaDb.Categorias.FirstOrDefaultAsync(c => c.Nombre.Trim() == catNombre);
                        if (catZona == null)
                        {
                            catZona = new ZonaCategoria { Nombre = catNombre };
                            zonaDb.Categorias.Add(catZona);
                            await zonaDb.SaveChangesAsync();
                        }

                        string sku = !string.IsNullOrWhiteSpace(articulo.codigo) ? articulo.codigo.Trim() : $"GM-{articulo.idarticulo}";
                        producto = new ZonaProducto
                        {
                            Nombre = articulo.nombre.Trim(),
                            Descripcion = desc,
                            Precio = articulo.precio_venta,
                            PrecioCompra = articulo.precio_compra,
                            CategoriaId = catZona.Id,
                            SKU = sku,
                            IsAvailable = true,
                            Stock = 0
                        };
                        zonaDb.Productos.Add(producto);
                        await zonaDb.SaveChangesAsync();
                    }

                    if (!articulo.zona_producto_id.HasValue || articulo.zona_producto_id != producto.Id)
                    {
                        articulo.zona_producto_id = producto.Id;
                        await gemaDb.SaveChangesAsync();
                    }

                    await zonaDb.Database.ExecuteSqlCommandAsync(
                        "EXEC sp_zona_sumar_stock @IdProducto, @Cantidad",
                        new SqlParameter("@IdProducto", SqlDbType.Int) { Value = producto.Id },
                        new SqlParameter("@Cantidad", linea.cantidad));

                    // Agregar linea en Zona si no existe
                    var zonaDetalleExiste = await zonaDb.TrasladoEmpresaDetalles
                        .AnyAsync(d => d.transfer_id == traslado.transfer_id && d.id_producto == producto.Id);

                    if (!zonaDetalleExiste)
                    {
                        zonaDb.TrasladoEmpresaDetalles.Add(new ZonaTrasladoEmpresaDetalle
                        {
                            transfer_id = traslado.transfer_id,
                            id_producto = producto.Id,
                            nombre_producto = producto.Nombre,
                            cantidad = linea.cantidad,
                            precio = articulo.precio_venta,
                            estado_linea = "Ok"
                        });
                    }

                    linea.id_producto_zona = producto.Id;
                    linea.estado_linea = "Ok";
                }

                var zonaHeader = await zonaDb.TrasladosEmpresa.FindAsync(traslado.transfer_id);
                if (zonaHeader != null) { zonaHeader.estado = "Completado"; zonaHeader.actualizado_en = DateTime.Now; }

                zonaDb.TrasladoEmpresaLogs.Add(new ZonaTrasladoEmpresaLog
                {
                    transfer_id = traslado.transfer_id,
                    evento = "completado",
                    detalle = $"Completado por worker (intento {traslado.intentos + 1}).",
                    creado_en = DateTime.Now
                });
                await zonaDb.SaveChangesAsync();

                traslado.estado = "Completado";
                traslado.ultimo_error = null;
                traslado.proximo_intento = null;
                traslado.actualizado_en = DateTime.Now;

                gemaDb.TrasladoEmpresaLogs.Add(new TrasladoEmpresaLog
                {
                    transfer_id = traslado.transfer_id,
                    evento = "completado",
                    detalle = $"Completado por worker en intento {traslado.intentos + 1}.",
                    creado_en = DateTime.Now
                });
                await gemaDb.SaveChangesAsync();

                _logger.LogInformation("Saliente {id} completado por worker.", traslado.transfer_id);
            }
            catch (Exception ex)
            {
                traslado.intentos++;
                traslado.ultimo_error = ex.Message;
                traslado.proximo_intento = DateTime.Now.AddMinutes(traslado.intentos * 5);
                traslado.actualizado_en = DateTime.Now;

                _logger.LogWarning("Reintento fallido para {id} (intento {n}): {msg}",
                    traslado.transfer_id, traslado.intentos, ex.Message);

                if (traslado.intentos >= MaxIntentos)
                    await MoverAExcepcion(traslado, gemaDb);
                else
                    await gemaDb.SaveChangesAsync();
            }
        }

        private async Task MoverAExcepcion(TrasladoEmpresa traslado, DbContextSistema gemaDb)
        {
            DateTime ahora = DateTime.Now;
            traslado.estado = "Excepcion";
            traslado.actualizado_en = ahora;

            int lineasError = traslado.Detalles?.Count(d => d.estado_linea != "Ok") ?? 0;

            gemaDb.TrasladoEmpresaExcepciones.Add(new TrasladoEmpresaExcepcion
            {
                transfer_id = traslado.transfer_id,
                nombre_producto = $"{lineasError} línea(s) con error",
                motivo = "max_reintentos_alcanzado",
                estado = "pendiente",
                creado_en = ahora
            });
            gemaDb.TrasladoEmpresaLogs.Add(new TrasladoEmpresaLog
            {
                transfer_id = traslado.transfer_id,
                evento = "excepcion",
                detalle = $"Máximo de {MaxIntentos} reintentos alcanzado. Último error: {traslado.ultimo_error}",
                creado_en = ahora
            });
            await gemaDb.SaveChangesAsync();

            _logger.LogError("Traslado {id} movido a Excepcion tras {n} reintentos.", traslado.transfer_id, MaxIntentos);
        }
    }
}
