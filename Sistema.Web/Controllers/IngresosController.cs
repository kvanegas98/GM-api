using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema.Datos;
using Sistema.Entidades.Almacen;
using Sistema.Entidades.Ventas.Credito;
using Sistema.Web.Models.Almacen.Ingreso;

namespace Sistema.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngresosController : ControllerBase
    {
        private readonly DbContextSistema _context;

        public IngresosController(DbContextSistema context)
        {
            _context = context;
        }

        // GET: api/Ingresos/Listar
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<IngresoViewModel>> Listar()
        {
            var ingreso = await _context.Ingresos
                .Include(i => i.usuario)
                .Include(i => i.persona)
                .OrderByDescending(i => i.idingreso)
                .ToListAsync();

            return ingreso.Select(i => new IngresoViewModel
            {
                idingreso = i.idingreso,
                idproveedor = i.idproveedor,
                proveedor = i.persona.nombre,
                idusuario = i.idusuario,
                usuario = i.usuario.nombre,
                tipo_comprobante = i.tipo_comprobante,
                serie_comprobante = i.serie_comprobante,
                num_comprobante = i.num_comprobante,
                fecha_hora = i.fecha_hora,
                impuesto = i.impuesto,
                total = i.total,
                estado = i.estado
            });

        }
        // GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]
        public async Task<IEnumerable<IngresoViewModel>> ConsultaFechas([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {
            var ingreso = await _context.Ingresos
                .Include(i => i.usuario)
                .Include(i => i.persona)
                .Where(i => i.fecha_hora.Date >= FechaInicio.Date)
                .Where(i => i.fecha_hora.Date <= FechaFin.Date)
                .OrderByDescending(i => i.idingreso)
                .Take(100)
                .ToListAsync();

            return ingreso.Select(i => new IngresoViewModel
            {
                idingreso = i.idingreso,
                idproveedor = i.idproveedor,
                proveedor = i.persona.nombre,
                idusuario = i.idusuario,
                usuario = i.usuario.nombre,
                tipo_comprobante = i.tipo_comprobante,
                serie_comprobante = i.serie_comprobante,
                num_comprobante = i.num_comprobante,
                fecha_hora = i.fecha_hora,
                impuesto = i.impuesto,
                total = i.total,
                estado = i.estado
            });

        }



        // GET: api/Ingresos/ListarFiltro/texto
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]/{texto}")]
        public async Task<IEnumerable<IngresoViewModel>> ListarFiltro([FromRoute] string texto)
        {
            var ingreso = await _context.Ingresos
                .Include(i => i.usuario)
                .Include(i => i.persona)
                .Where(i => i.num_comprobante.Contains(texto))
                .OrderByDescending(i => i.idingreso)
                .ToListAsync();

            return ingreso.Select(i => new IngresoViewModel
            {
                idingreso = i.idingreso,
                idproveedor = i.idproveedor,
                proveedor = i.persona.nombre,
                idusuario = i.idusuario,
                usuario = i.usuario.nombre,
                tipo_comprobante = i.tipo_comprobante,
                serie_comprobante = i.serie_comprobante,
                num_comprobante = i.num_comprobante,
                fecha_hora = i.fecha_hora,
                impuesto = i.impuesto,
                total = i.total,
                estado = i.estado
            });

        }



        // GET: api/Ingresos/ListarDetalles
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]/{idingreso}")]
        public async Task<IEnumerable<DetalleViewModel>> ListarDetalles([FromRoute] int idingreso)
        {
            var detalle = await _context.DetallesIngresos
                .Include(a => a.articulo)
                .Where(d => d.idingreso == idingreso)
                .ToListAsync();

            return detalle.Select(d => new DetalleViewModel
            {
                idarticulo = d.idarticulo,
                articulo = d.articulo.nombre,
                cantidad = d.cantidad,
                precio = d.precio,
                precio_venta= d.precio_venta
            });

        }

        // POST: api/Ingresos/Crear
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPost("[action]")]
        public async Task<IActionResult> Crear([FromBody] CrearViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var fechaHora = DateTime.Now;
            try
            {

                Ingreso ingreso = new Ingreso
                {
                    idproveedor = model.idproveedor,
                    idusuario = model.idusuario,
                    tipo_comprobante = model.tipo_comprobante,
                    serie_comprobante = model.serie_comprobante,
                    num_comprobante = model.num_comprobante,
                    fecha_hora = fechaHora,
                    impuesto = model.impuesto,
                    total = model.total,
                    estado = model.tipo_comprobante.Equals("CONTADO") ? "CANCELADO" : "PENDIENTE"
                };

                if (ingreso.tipo_comprobante.Equals("CREDITO"))
                {
                    var CreditoExistente = _context.Credito.Where(c => c.Id_Estado == 1).SingleOrDefault(c => c.Id_Persona == ingreso.idproveedor);
                    if (CreditoExistente == null)
                    {
                        Credito nc = new Credito(Id_Estado: 1,
                                            Id_Persona: ingreso.idproveedor, _primerCredito: DateTime.Now);
                        _context.Credito.Add(nc);
                        await _context.SaveChangesAsync();
                        _context.Personas.FirstOrDefault(c => c.idpersona == ingreso.idproveedor).Id_Credito = nc.Id_Credito;
                        ingreso.IdCredito = nc.Id_Credito;
                    }
                    else
                    {
                        ingreso.IdCredito = CreditoExistente.Id_Credito;
                    }
                }
                _context.Ingresos.Add(ingreso);
                await _context.SaveChangesAsync();
                model.detalles.Select(c => new DetalleIngreso
                {
                    //idventa = venta.idventa,
                    //idarticulo = c.idarticulo,
                    //cantidad = c.cantidad,
                    //precio = c.precio,
                    //descuento = c.descuento

                    idingreso = ingreso.idingreso,
                    idarticulo = c.idarticulo,
                    cantidad = c.cantidad,
                    precio = c.precio,
                    precio_venta = c.precio_venta
                });
                model.detalles.ForEach(c =>
                {
                    var stock = _context.SucursalArituclo.Where(a => a.IdArticulo == c.idarticulo && a.IdSucursal == model.idSucursal).FirstOrDefault();
                     if (stock == null)
                     {
                        _context.SucursalArituclo.Add(new SucursalArticulo
                        {
                            IdArticulo = c.idarticulo,
                            Stock = c.cantidad,
                            IdSucursal = model.idSucursal == 0 ? 1 : model.idSucursal
                        });
                    }
                    else
                    {
                        stock.Stock = stock.Stock + c.cantidad;
                    }

                });
                await _context.SaveChangesAsync();
                _context.DetallesIngresos.AddRange(model.detalles.Select(c => new DetalleIngreso
                {
                    idingreso = ingreso.idingreso,
                    idarticulo = c.idarticulo,
                    cantidad = c.cantidad,
                    precio = c.precio,
                    precio_venta = c.precio_venta
                }));

                await _context.SaveChangesAsync();
            }

            catch (Exception ex)
            {
                return BadRequest();
            }

            return Ok();
        }


        // POST: api/Ventas/Crear
        //[Authorize(Roles = "Vendedor,Administrador")]
        //[HttpPost("[action]")]
        //public async Task<IActionResult> Crear([FromBody] CrearViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var fechaHora = DateTime.Now;


        //    try
        //    {
        //        string Codigo = (_context.Ventas.Select(c => int.Parse(c.CodigoFactura)).Max() + 1).ToString();
        //        Venta venta = new Venta
        //        {
        //            idcliente = model.idcliente,
        //            idusuario = model.idusuario,
        //            tipo_comprobante = model.tipo_comprobante,
        //            fecha_hora = fechaHora,
        //            impuesto = model.impuesto,
        //            total = model.total,
        //            CodigoFactura = Codigo,
        //            estado = model.tipo_comprobante.Equals("CONTADO") ? "CANCELADO" : "PENDIENTE"
        //        };
        //        if (venta.tipo_comprobante.Equals("CREDITO"))
        //        {
        //            var CreditoExistente = _context.Credito.Where(c => c.Id_Estado == 1).SingleOrDefault(c => c.Id_Persona == venta.idcliente);
        //            if (CreditoExistente == null)
        //            {
        //                Credito nc = new Credito(Id_Estado: 1,
        //                                    Id_Persona: venta.idcliente);
        //                _context.Credito.Add(nc);
        //                await _context.SaveChangesAsync();
        //                _context.Personas.FirstOrDefault(c => c.idpersona == venta.idcliente).Id_Credito = nc.Id_Credito;
        //                venta.IdCredito = nc.Id_Credito;
        //            }
        //            else
        //            {
        //                venta.IdCredito = CreditoExistente.Id_Credito;
        //            }
        //        }
        //        _context.Ventas.Add(venta);
        //        await _context.SaveChangesAsync();
        //        model.detalles.Select(c => new DetalleVenta
        //        {
        //            idventa = venta.idventa,
        //            idarticulo = c.idarticulo,
        //            cantidad = c.cantidad,
        //            precio = c.precio,
        //            descuento = c.descuento
        //        });
        //        _context.DetallesVentas.AddRange(model.detalles.Select(c => new DetalleVenta
        //        {
        //            idventa = venta.idventa,
        //            idarticulo = c.idarticulo,
        //            cantidad = c.cantidad,
        //            precio = c.precio,
        //            descuento = c.descuento
        //        }));
        //        /* var id = venta.idventa;
        //         foreach (var det in model.detalles)
        //         {
        //             DetalleVenta detalle = new DetalleVenta
        //             {
        //                 idventa = id,
        //                 idarticulo = det.idarticulo,
        //                 cantidad = det.cantidad,
        //                 precio = det.precio,
        //                 descuento=det.descuento
        //             };
        //             _context.DetallesVentas.Add(detalle);
        //         }*/
        //        await _context.SaveChangesAsync();

        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest();
        //    }

        //    return Ok();
        //}



        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPut("[action]/{id}")]
        public async Task<IActionResult> Anular([FromRoute] int id)
        {

            if (id <= 0)
            {
                return BadRequest();
            }

            var ingreso = await _context.Ingresos.FirstOrDefaultAsync(c => c.idingreso == id);

            if (ingreso == null)
            {
                return NotFound();
            }

            ingreso.estado = "Anulado";

            try
            {
                await _context.SaveChangesAsync();
                // Inicio de código para devolver stock
                // 1. Obtenemos los detalles
                var detalle = await _context.DetallesIngresos.Include(a => a.articulo).Where(d => d.idingreso == id).ToListAsync();
                //2. Recorremos los detalles
                foreach (var det in detalle)
                {
                    //Obtenemos el artículo del detalle actual
                    var articulo = await _context.Articulos.FirstOrDefaultAsync(a => a.idarticulo == det.articulo.idarticulo);
                    var stock = await _context.SucursalArituclo.FirstOrDefaultAsync(a => a.IdArticulo == det.articulo.idarticulo && a.IdSucursal == 4);
                    //actualizamos el stock
                    stock.Stock =  stock.Stock - det.cantidad;
                    //Guardamos los cambios
                    await _context.SaveChangesAsync();
                }
                // Fin del código para devolver stock
            }
            catch (DbUpdateConcurrencyException)
            {
                // Guardar Excepción
                return BadRequest();
            }

            return Ok();
        }


        private bool IngresoExists(int id)
        {
            return _context.Ingresos.Any(e => e.idingreso == id);
        }
    }
}