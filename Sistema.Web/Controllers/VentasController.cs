using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Remotion.Linq.Clauses;
using Remotion.Linq.Clauses.ResultOperators;
using Sistema.Datos;
using Sistema.Entidades.Ventas;
using Sistema.Entidades.Ventas.Credito;
using Sistema.Web.Models.Error;
using Sistema.Web.Models.Ventas.Vendedor;
using Sistema.Web.Models.Ventas.Venta;

namespace Sistema.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasController : ControllerBase
    {
        private readonly DbContextSistema _context;
        private decimal utillidad;

        public VentasController(DbContextSistema context)
        {
            _context = context;
        }

        // GET: api/Ventas/Listar
        [Authorize(Roles = "Vendedor,Administrador")]
        //  [HttpGet("[action]")]
        //public async Task<IEnumerable<VentaViewModel>> Listar()
        [HttpGet("[action]/{idSucursal}")]
        public async Task<IEnumerable<VentaViewModel>> Listar([FromRoute] int idSucursal)
        {


            // var top = _context.Ventas.GroupBy(c => c.idusuario);
            var venta = await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Include(v => v.sucursal)
                .Where(x => x.IdSucursal == idSucursal)
                .OrderByDescending(v => v.idventa)
                .Take(2000)
                .ToListAsync();
            return venta.Select(v => new VentaViewModel
            {
                idventa = v.idventa,
                idcliente = v.idcliente,
                cliente = v.idcliente == 49 ? v.nombreCliente : v.persona.nombre,
                sucursal = v.sucursal.nombre,
                idsucursal = v.sucursal.idSucursal,
                num_documento = v.persona.num_documento,
                direccion = v.persona.direccion,
                telefono = v.persona.telefono,
                email = v.persona.email,
                idusuario = v.idusuario,
                usuario = v.usuario.nombre,
                tipo_comprobante = v.tipo_comprobante,
                CodigoFactura = v.CodigoFactura,
                fecha_hora = v.fecha_hora,
                impuesto = v.impuesto,
                total = v.total,
                subTotal = v.total - v.impuesto,
                nombreCliente = v.nombreCliente,
                departamento = v.departamento,
                estado = v.estado,
                _telefono = v.telefono,
                utilidad = v.utilidad,
                tipoenvio = v.tipo_envio,
                tasaCambio = v.tasaCambio,
                totalDolar = v.totalDolar

            });

        }

      //  [Authorize(Roles = "Vendedor,Administrador")]
        //  [HttpGet("[action]")]
        //public async Task<IEnumerable<VentaViewModel>> Listar()
        [HttpGet("[action]/{idVenta}")]
        public async Task<IEnumerable<VentaViewModel>> ListarMaestro([FromRoute] int idVenta)
        {
            var venta = await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Include(v => v.sucursal)
                .Where(x => x.idventa == idVenta)
                .OrderByDescending(v => v.idventa)
                .ToListAsync();
            return venta.Select(v => new VentaViewModel
            {
                idventa = v.idventa,
                idcliente = v.idcliente,
                cliente = v.idcliente == 49 ? v.nombreCliente : v.persona.nombre,
                sucursal = v.sucursal.nombre,
                idsucursal = v.sucursal.idSucursal,
                num_documento = v.persona.num_documento,
                direccion = v.persona.direccion,
                telefono = v.persona.telefono,
                email = v.persona.email,
                idusuario = v.idusuario,
                usuario = v.usuario.nombre,
                tipo_comprobante = v.tipo_comprobante,
                CodigoFactura = v.CodigoFactura,
                fecha_hora = v.fecha_hora,
                impuesto = v.impuesto,
                total = v.total,
                subTotal = v.total - v.impuesto,
                nombreCliente = v.nombreCliente,
                departamento = v.departamento,
                estado = v.estado,
                _telefono = v.telefono,
                utilidad = v.utilidad,
                tipoenvio = v.tipo_envio,
                tasaCambio = v.tasaCambio,
                totalDolar = v.totalDolar

            });






        }

        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaViewModel>> ListarAnularVentas()
        {
            var top = _context.Ventas.GroupBy(c => c.idusuario);
            var venta = await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Include(v => v.sucursal)
                .OrderByDescending(v => v.idventa)
                .ToListAsync();
            return venta.Select(v => new VentaViewModel
            {
                idventa = v.idventa,
                idcliente = v.idcliente,
                cliente = v.persona.nombre,
                sucursal = v.sucursal.nombre,
                idsucursal = v.sucursal.idSucursal,
                num_documento = v.persona.num_documento,
                direccion = v.persona.direccion,
                telefono = v.persona.telefono,
                email = v.persona.email,
                idusuario = v.idusuario,
                usuario = v.usuario.nombre,
                tipo_comprobante = v.tipo_comprobante,
                CodigoFactura = v.CodigoFactura,
                fecha_hora = v.fecha_hora,
                impuesto = v.impuesto,
                total = v.total,
                estado = v.estado
            });

        }
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]

        public async Task<IEnumerable<object>> CantidadCategoriaVendidas([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {
            try
            {
                var sucursales = _context.Sucursal
                    .Select(s => s.idSucursal)
                    .ToList();

                var ventas = _context.Ventas
                    .Where(v => v.estado != "Anulado" && v.fecha_hora >= FechaInicio.Date && v.fecha_hora.Date <= FechaFin)
                    .Join(_context.DetallesVentas, v => v.idventa, dv => dv.idventa, (v, dv) => new { v, dv })
                    .Join(_context.Articulos, vd => vd.dv.idarticulo, a => a.idarticulo, (vd, a) => new { vd, a })
                    .Join(_context.Categorias, va => va.a.idcategoria, c => c.idcategoria, (va, c) => new { va, c })
                    .Join(_context.Sucursal, vac => vac.va.vd.v.IdSucursal, s => s.idSucursal, (vac, s) => new
                    {
                        Categoria = vac.c.nombre,
                        IdSucursal = s.idSucursal,
                        TotalPiezas = vac.va.vd.dv.cantidad
                    })
                    .GroupBy(x => new { x.Categoria, x.IdSucursal })
                    .Select(g => new
                    {
                        g.Key.Categoria,
                        g.Key.IdSucursal,
                        TotalPiezas = g.Sum(x => x.TotalPiezas)
                    })
                    .ToList();

                var resultado = ventas
                    .GroupBy(v => v.Categoria)
                    .Select(g =>
                    {
                        var totales = sucursales.ToDictionary(
                            idSucursal => idSucursal.ToString(),
                            idSucursal => (object)(g.FirstOrDefault(x => x.IdSucursal == idSucursal)?.TotalPiezas ?? 0)
                        );

                        var categoriaDict = new Dictionary<string, object>(totales);
                        categoriaDict["categoria"] = g.Key;
                        categoriaDict["totalGeneral"] = g.Sum(x => x.TotalPiezas);

                        return categoriaDict;
                    })
                    .ToList();


                return resultado;
            }
            catch (Exception ex)
            {
                throw;
            }
        }




        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]

        public async Task<IEnumerable<VentaViewModel>> ListarAnularVentasPorFecha([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {
            var top = _context.Ventas.GroupBy(c => c.idusuario);
            var venta = await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Include(v => v.sucursal)
                .Where(i => i.fecha_hora.Date >= FechaInicio.Date)
                .Where(i => i.fecha_hora.Date <= FechaFin.Date)
                .OrderByDescending(v => v.idventa)
                .ToListAsync();
            return venta.Select(v => new VentaViewModel
            {
                idventa = v.idventa,
                idcliente = v.idcliente,
                cliente = v.persona.nombre,
                sucursal = v.sucursal.nombre,
                idsucursal = v.sucursal.idSucursal,
                num_documento = v.persona.num_documento,
                direccion = v.persona.direccion,
                telefono = v.persona.telefono,
                email = v.persona.email,
                idusuario = v.idusuario,
                usuario = v.usuario.nombre,
                tipo_comprobante = v.tipo_comprobante,
                CodigoFactura = v.CodigoFactura,
                fecha_hora = v.fecha_hora,
                impuesto = v.impuesto,
                total = v.total,
                estado = v.estado
            });

        }

        //// GET: api/Ventas/Listar
        //[Authorize(Roles = "Vendedor,Administrador")]
        //[HttpGet("[action]")]
        //public async Task<IEnumerable<VentaViewModel>> Listar()
        //{

        //    var query = (from c in _context.Ventas
        //                 join v in _context.Usuarios on c.idusuario equals v.idusuario into x
        //                 join p in _context.Personas on c.idcliente equals p.idpersona into a

        //                 orderby c.idventa descending
        //                 //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
        //                   select new 
        //                 {


        //                    idventa = c.idventa,
        //                     idcliente = c.idcliente,
        //                     cliente = c.persona.nombre,
        //                     num_documento = c.persona.num_documento,
        //                     direccion = c.persona.direccion,
        //                     telefono = c.persona.telefono,
        //                     email = c.persona.email,
        //                     idusuario = c.idusuario,
        //                     usuario = c.usuario.nombre,
        //                     tipo_comprobante = c.tipo_comprobante,
        //                     CodigoFactura = c.CodigoFactura,
        //                     fecha_hora = c.fecha_hora,
        //                     impuesto = c.impuesto,
        //                     total = c.total,
        //                     estado = c.estado

        //                 }



        //         ).ToList();


        //   // var query2 = query.OrderByDescending(x => x.Total).Take(30);

        //    List<VentaViewModel> list = new List<VentaViewModel>();

        //    foreach (var item in query)
        //    {
        //        VentaViewModel vm = new VentaViewModel();

        //        vm.idventa = item.idventa;
        //        vm.idcliente = item.idcliente;
        //        vm.cliente = item.cliente;
        //        vm.num_documento = item.num_documento;
        //        vm.direccion = item.direccion;
        //        vm.telefono = item.telefono;
        //        vm.email = item.email;
        //        vm.idusuario = item.idusuario;
        //        vm.usuario = item.usuario;
        //        vm.tipo_comprobante = item.tipo_comprobante;
        //        vm.CodigoFactura = item.CodigoFactura;
        //        vm.fecha_hora = item.fecha_hora;
        //        vm.impuesto = item.impuesto;
        //        vm.total = item.total;
        //        vm.estado = item.estado;

        //        //vm.nombre = item.idventa;
        //        //vm.ventastotales = item.Total;
        //        list.Add(vm);

        //    }

        //    return list;
        //}

        //[Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaViewModel>> ListarContado()
        {
            var top = _context.Ventas.GroupBy(c => c.idusuario);
            var venta = await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Where(v => v.tipo_comprobante.Equals("CONTADO") && v.tipo_comprobante != "Anulado")
                .OrderByDescending(v => v.idventa)
                .ToListAsync();
            return venta.Select(v => new VentaViewModel
            {
                idventa = v.idventa,
                idcliente = v.idcliente,
                cliente = v.persona.nombre,
                num_documento = v.persona.num_documento,
                direccion = v.persona.direccion,
                telefono = v.persona.telefono,
                email = v.persona.email,
                idusuario = v.idusuario,
                usuario = v.usuario.nombre,
                tipo_comprobante = v.tipo_comprobante,
                CodigoFactura = v.CodigoFactura,
                fecha_hora = v.fecha_hora,
                impuesto = v.impuesto,
                total = v.total,
                estado = v.estado
            }); ;

        }


        //[Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaViewModel>> ListarCredito()
        {
            var top = _context.Ventas.GroupBy(c => c.idusuario);
            var venta = await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Where(v => v.tipo_comprobante.Equals("CREDITO") && v.tipo_comprobante != "Anulado")
                .OrderByDescending(v => v.idventa)
                .ToListAsync();
            return venta.Select(v => new VentaViewModel
            {
                idventa = v.idventa,
                idcliente = v.idcliente,
                cliente = v.persona.nombre,
                num_documento = v.persona.num_documento,
                direccion = v.persona.direccion,
                telefono = v.persona.telefono,
                email = v.persona.email,
                idusuario = v.idusuario,
                usuario = v.usuario.nombre,
                tipo_comprobante = v.tipo_comprobante,
                CodigoFactura = v.CodigoFactura,
                fecha_hora = v.fecha_hora,
                impuesto = v.impuesto,
                total = v.total,
                estado = v.estado
            }); ;

        }

        // GET: api/Ventas/VentasMes12
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<ConsultaViewModel>> VentasMes12()
        {
            var consulta = await _context.Ventas
                .Where(z => z.estado != "Anulado")
                .GroupBy(v => v.fecha_hora.Month)
                .Select(x => new { etiqueta = x.Key, valor = x.Sum(v => v.total) })
                .OrderByDescending(x => x.etiqueta)
                .Take(12)
                .ToListAsync();

            return consulta.Select(v => new ConsultaViewModel
            {
                etiqueta = v.etiqueta.ToString(),
                valor = v.valor
            }); ;

        }

        // GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}/{idsucursal}")]
        public async Task<IEnumerable<VentaViewModel>> ConsultaFechas([FromRoute] DateTime FechaInicio, DateTime FechaFin, int idsucursal)
        {
            return await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Where(i => i.fecha_hora.Date >= FechaInicio.Date)
                .Where(i => i.fecha_hora.Date <= FechaFin.Date)
                .Where(v => v.estado != "Anulado")
                .Where(v => v.IdSucursal == idsucursal)
                .OrderByDescending(v => v.idventa)
                // .Take(100)
                .Select(v => new VentaViewModel
                {
                    // fechaH = v.fecha_hora.ToString("dd/MM/yyyy"),
                    idventa = v.idventa,
                    idcliente = v.idcliente,
                    cliente = v.persona.nombre,
                    num_documento = v.persona.num_documento,
                    direccion = v.persona.direccion,
                    telefono = v.persona.telefono,
                    email = v.persona.email,
                    idusuario = v.idusuario,
                    usuario = v.usuario.nombre,
                    tipo_comprobante = v.tipo_comprobante,
                    fecha_hora = v.fecha_hora.Date,
                    fechaexcel = v.fecha_hora.Date.ToString("dd/MM/yyyy"),
                    impuesto = v.impuesto,
                    CodigoFactura = v.CodigoFactura,
                    subTotal = v.total - v.impuesto,
                    total = v.total,
                    estado = v.estado,
                    utilidad = v.utilidad,
                    tipoenvio = v.tipo_envio,
                    tasaCambio = v.tasaCambio,
                    totalDolar = v.totalDolar
                })
                .ToListAsync();

        }

        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaVentasClientes()
        {



            var vent = _context.Ventas;

            //      ).ToList();


            var query = (from c in _context.Personas
                         join v in _context.Ventas on c.idpersona equals v.idcliente into x
                         // group u by u.nombre into g
                         where c.tipo_persona == "Cliente" && c.idpersona != 49


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = c.nombre,
                             //  Total = v.Sum(x => x.ventas)
                             // Total = x.Sum(a=> a.total - a.impuesto),
                             Total = x.Where(a => a.estado != "Anulado").Sum(a => a.total - a.impuesto)

                         }

                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total).Take(30);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;

            //      


        }


        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaVentasClientesContado()
        {



            var vent = _context.Ventas;

            //      ).ToList();


            var query = (from c in _context.Personas
                         join v in _context.Ventas on c.idpersona equals v.idcliente into x
                         // group u by u.nombre into g
                         where c.tipo_persona == "Cliente" && c.idpersona != 49


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = c.nombre,
                             //  Total = v.Sum(x => x.ventas)
                             // Total = x.Sum(a=> a.total - a.impuesto),
                             Total = x.Where(a => a.estado != "Anulado" && a.tipo_comprobante == "CONTADO").Sum(a => a.total - a.impuesto)

                         }

                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total).Take(30);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;

            //      


        }



        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaVentasClientesCredito()
        {



            var vent = _context.Ventas;

            //      ).ToList();


            var query = (from c in _context.Personas
                         join v in _context.Ventas on c.idpersona equals v.idcliente into x
                         // group u by u.nombre into g
                         where c.tipo_persona == "Cliente" && c.idpersona != 49


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = c.nombre,
                             //  Total = v.Sum(x => x.ventas)
                             // Total = x.Sum(a=> a.total - a.impuesto),
                             Total = x.Where(a => a.estado != "Anulado" && a.tipo_comprobante == "CREDITO").Sum(a => a.total - a.impuesto)

                         }

                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total).Take(30);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;

            //      


        }



        //   GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaVentasVendedores()
        {



            var vent = _context.Ventas;

            //      ).ToList();


            var query = (from u in _context.Usuarios
                         join v in _context.Ventas on u.idusuario equals v.idusuario into x
                         // group u by u.nombre into g
                         where u.condicion == true


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = u.nombre,
                             //  Total = v.Sum(x => x.ventas)
                             // Total = x.Sum(a=> a.total - a.impuesto),
                             Total = x.Where(a => a.estado != "Anulado").Sum(a => a.total - a.impuesto)

                         }

                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;

            //      


        }


        //   GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaVentasVendedoresContado()
        {



            var vent = _context.Ventas;

            //      ).ToList();


            var query = (from u in _context.Usuarios
                         join v in _context.Ventas on u.idusuario equals v.idusuario into x
                         // group u by u.nombre into g
                         where u.condicion == true


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = u.nombre,
                             //  Total = v.Sum(x => x.ventas)
                             // Total = x.Sum(a=> a.total - a.impuesto),
                             Total = x.Where(a => a.estado != "Anulado" && a.tipo_comprobante == "CONTADO").Sum(a => a.total - a.impuesto)

                         }

                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;

            //      


        }

        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaVentasVendedoresCredito()
        {



            var vent = _context.Ventas;

            //      ).ToList();


            var query = (from u in _context.Usuarios
                         join v in _context.Ventas on u.idusuario equals v.idusuario into x
                         // group u by u.nombre into g
                         where u.condicion == true


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = u.nombre,
                             //  Total = v.Sum(x => x.ventas)
                             // Total = x.Sum(a=> a.total - a.impuesto),
                             Total = x.Where(a => a.estado != "Anulado" && a.tipo_comprobante == "CREDITO").Sum(a => a.total - a.impuesto)

                         }

                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;

            //      


        }



        // GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]

        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaFechasVendedores([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {




            var query = (from u in _context.Usuarios
                         join v in _context.Ventas on u.idusuario equals v.idusuario into x
                         // group u by u.nombre into g
                         where u.condicion == true


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = u.nombre,

                             Total = x.Where(a => a.fecha_hora.Date >= FechaInicio.Date && a.fecha_hora.Date <= FechaFin.Date && a.estado != "Anulado").Sum(a => a.total - a.impuesto)

                         }
                  // FechaInicio.Date
                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;


        }


        // GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]

        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaFechasVendedoresContado([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {




            var query = (from u in _context.Usuarios
                         join v in _context.Ventas on u.idusuario equals v.idusuario into x
                         // group u by u.nombre into g
                         where u.condicion == true


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = u.nombre,

                             Total = x.Where(a => a.fecha_hora.Date >= FechaInicio.Date && a.fecha_hora.Date <= FechaFin.Date && a.estado != "Anulado" && a.tipo_comprobante == "CONTADO").Sum(a => a.total - a.impuesto)

                         }
                  // FechaInicio.Date
                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;


        }

        // GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]

        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaFechasVendedoresCredito([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {




            var query = (from u in _context.Usuarios
                         join v in _context.Ventas on u.idusuario equals v.idusuario into x
                         // group u by u.nombre into g
                         where u.condicion == true


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = u.nombre,

                             Total = x.Where(a => a.fecha_hora.Date >= FechaInicio.Date && a.fecha_hora.Date <= FechaFin.Date && a.estado != "Anulado" && a.tipo_comprobante == "CREDITO").Sum(a => a.total - a.impuesto)

                         }
                  // FechaInicio.Date
                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;


        }



        // GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]

        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaFechasClientes([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {




            var query = (from c in _context.Personas
                         join v in _context.Ventas on c.idpersona equals v.idcliente into x
                         // group u by u.nombre into g
                         where c.idpersona != 49 && c.tipo_persona == "Cliente"


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = c.nombre,

                             Total = x.Where(a => a.fecha_hora.Date >= FechaInicio.Date && a.fecha_hora.Date <= FechaFin.Date && a.estado != "Anulado").Sum(a => a.total - a.impuesto)

                         }
                  // FechaInicio.Date
                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total).Take(30);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;


        }

        // GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]

        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaFechasClientesContado([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {




            var query = (from c in _context.Personas
                         join v in _context.Ventas on c.idpersona equals v.idcliente into x
                         // group u by u.nombre into g
                         where c.idpersona != 49 && c.tipo_persona == "Cliente"


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = c.nombre,

                             Total = x.Where(a => a.fecha_hora.Date >= FechaInicio.Date && a.fecha_hora.Date <= FechaFin.Date && a.estado != "Anulado" && a.tipo_comprobante == "CONTADO").Sum(a => a.total - a.impuesto)

                         }
                  // FechaInicio.Date
                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total).Take(30);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;


        }

        // GET: api/Ventas/ConsultaFechas/FechaInicio/FechaFin
        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]

        public async Task<IEnumerable<VentaVendedorViewModel>> ConsultaFechasClientesCredito([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {




            var query = (from c in _context.Personas
                         join v in _context.Ventas on c.idpersona equals v.idcliente into x
                         // group u by u.nombre into g
                         where c.idpersona != 49 && c.tipo_persona == "Cliente"


                         //select new { Nombre = u.nombre, Total = _context.Ventas.Sum(x => x.total) }
                         select new
                         {
                             Nombre = c.nombre,

                             Total = x.Where(a => a.fecha_hora.Date >= FechaInicio.Date && a.fecha_hora.Date <= FechaFin.Date && a.estado != "Anulado" && a.tipo_comprobante == "CREDITO").Sum(a => a.total - a.impuesto)

                         }
                  // FechaInicio.Date
                  ).ToList();

            // var query2 = query.OrderByDescending(x => x.Total);
            var query2 = query.OrderByDescending(x => x.Total).Take(30);

            List<VentaVendedorViewModel> list = new List<VentaVendedorViewModel>();

            foreach (var item in query2)
            {
                VentaVendedorViewModel vm = new VentaVendedorViewModel();

                vm.nombre = item.Nombre;
                vm.ventastotales = item.Total;
                list.Add(vm);

            }

            return list;


        }



        //private decimal SumResultOperator(decimal total)
        //{
        //    throw new NotImplementedException();
        //}

        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]
        public async Task<IEnumerable<VentaViewModel>> ConsultaFechasContado([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {
            return await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Where(i => i.fecha_hora.Date >= FechaInicio.Date)
                .Where(i => i.fecha_hora.Date <= FechaFin.Date)
                .Where(i => i.tipo_comprobante.Equals("CONTADO") && i.tipo_comprobante != "Anulado")
                .OrderByDescending(v => v.idventa)
                .Select(v => new VentaViewModel
                {
                    // fechaH = v.fecha_hora.ToString("dd/MM/yyyy"),
                    idventa = v.idventa,
                    idcliente = v.idcliente,
                    cliente = v.persona.nombre,
                    num_documento = v.persona.num_documento,
                    direccion = v.persona.direccion,
                    telefono = v.persona.telefono,
                    email = v.persona.email,
                    idusuario = v.idusuario,
                    usuario = v.usuario.nombre,
                    tipo_comprobante = v.tipo_comprobante,
                    fecha_hora = v.fecha_hora.Date,
                    impuesto = v.impuesto,
                    CodigoFactura = v.CodigoFactura,
                    total = v.total,
                    estado = v.estado
                })
                .ToListAsync();

        }


        //[Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]
        public async Task<IEnumerable<VentaViewModel>> ConsultaFechasCredito([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {
            return await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Where(i => i.fecha_hora.Date >= FechaInicio.Date)
                .Where(i => i.fecha_hora.Date <= FechaFin.Date)
                .Where(i => i.tipo_comprobante.Equals("CREDITO"))
                .OrderByDescending(v => v.idventa)
                .Select(v => new VentaViewModel
                {
                    // fechaH = v.fecha_hora.ToString("dd/MM/yyyy"),
                    idventa = v.idventa,
                    idcliente = v.idcliente,
                    cliente = v.persona.nombre,
                    num_documento = v.persona.num_documento,
                    direccion = v.persona.direccion,
                    telefono = v.persona.telefono,
                    email = v.persona.email,
                    idusuario = v.idusuario,
                    usuario = v.usuario.nombre,
                    tipo_comprobante = v.tipo_comprobante,
                    fecha_hora = v.fecha_hora.Date,
                    impuesto = v.impuesto,
                    CodigoFactura = v.CodigoFactura,
                    total = v.total,
                    estado = v.estado
                })
                .ToListAsync();

        }

        // GET: api/Ventas/ListarFiltro/texto
        //[Authorize(Roles = "Vendedor,Administrador")]
        //  [HttpGet("[action]/{texto}")]
        [HttpGet("[action]/{idsucursal}/{texto}")]
        public async Task<IEnumerable<VentaViewModel>> ListarFiltro([FromRoute] int idsucursal, string texto)
        {
            var venta = await _context.Ventas
                .Include(v => v.usuario)
                .Include(v => v.persona)
                .Where(v => v.tipo_comprobante.Contains(texto) && v.IdSucursal == idsucursal)
                .OrderByDescending(v => v.idventa)
                .ToListAsync();

            return venta.Select(v => new VentaViewModel
            {
                idventa = v.idventa,
                idcliente = v.idcliente,
                cliente = v.persona.nombre,
                num_documento = v.persona.num_documento,
                direccion = v.persona.direccion,
                telefono = v.persona.telefono,
                email = v.persona.email,
                idusuario = v.idusuario,
                usuario = v.usuario.nombre,
                tipo_comprobante = v.tipo_comprobante,
                fecha_hora = v.fecha_hora,
                impuesto = v.impuesto,
                total = v.total,
                CodigoFactura = v.CodigoFactura,
                estado = v.estado
            });

        }



        // GET: api/Ventas/ListarDetalles
        /* [Authorize(Roles = "Vendedor,Administrador")]*/
        [HttpGet("[action]/{idventa}")]
        public async Task<IEnumerable<DetalleViewModel>> ListarDetalles([FromRoute] int idventa)
        {
            try
            {
                var detalle = await _context.DetallesVentas
                .Include(a => a.articulo)
                .Where(d => d.idventa == idventa)
                .OrderBy(x => x.lineNum ?? int.MaxValue)
                .ToListAsync();

                return detalle.Select(d => new DetalleViewModel
                {
                    idarticulo = d.idarticulo,
                    articulo = d.articulo.nombre,
                    codigo = d.articulo.codigo,
                    cantidad = d.cantidad,
                    precio = d.precio,
                    descuento = d.descuento
                });
            }
            catch (Exception ex)
            {

                throw;
            }
            

            /* return await _context.DetallesVentas
                 .Include(a => a.articulo)
                 .Where(d => d.idventa == idventa)
                 .Select(d => new DetalleViewModel
                 {
                     idarticulo = d.idarticulo,
                     articulo = d.articulo.nombre,
                     cantidad = d.cantidad,
                     precio = d.precio,
                     descuento = d.descuento
                 }).ToListAsync();*/
        }

        // POST: api/Ventas/Crear
        //[Authorize(Roles = "Vendedor,Administrador")]
        [HttpPost("[action]")]
        public async Task<IActionResult> Crear([FromBody] CrearViewModel model)
        {
            var mensajeError = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var fechaHora = DateTime.Now;

            using (IDbContextTransaction transaction = _context.Database.BeginTransaction())
            {

                try
                {
                    string Codigo = (_context.Ventas.Select(c => int.Parse(c.CodigoFactura)).Max() + 1).ToString();
                    //  string Codigo ="00001";

                    Venta venta = new Venta
                    {
                        idcliente = model.idcliente,
                        idusuario = model.idusuario,
                        IdSucursal = model.idsucursal,
                        tipo_comprobante = model.tipo_comprobante,
                        fecha_hora = fechaHora,
                        nombreCliente = model.nombreCliente,
                        telefono = model._telefono,
                        departamento = model.departamento,
                        impuesto = model.impuesto,
                        total = model.total,
                        totalDolar = model.totalDolar,
                        tasaCambio = model.tasacambio,
                        CodigoFactura = Codigo,
                        tipo_envio = model.tipoEnvio,
                        estado = model.tipo_comprobante.Equals("CONTADO") ? "CANCELADO" : "PENDIENTE"
                    };
                    if (venta.tipo_comprobante.Equals("CREDITO"))
                    {
                        var CreditoExistente = _context.Credito.Where(c => c.Id_Estado == 1).SingleOrDefault(c => c.Id_Persona == venta.idcliente);
                        if (CreditoExistente == null)
                        {
                            Credito nc = new Credito(Id_Estado: 1,
                                                Id_Persona: venta.idcliente, _primerCredito: DateTime.Now);
                            _context.Credito.Add(nc);
                            await _context.SaveChangesAsync();
                            _context.Personas.FirstOrDefault(c => c.idpersona == venta.idcliente).Id_Credito = nc.Id_Credito;
                            venta.IdCredito = nc.Id_Credito;
                        }
                        else
                        {
                            venta.IdCredito = CreditoExistente.Id_Credito;
                        }
                    }
                    _context.Ventas.Add(venta);
                    await _context.SaveChangesAsync();
                    model.detalles.Select(c => new DetalleVenta
                    {
                        idventa = venta.idventa,
                        idarticulo = c.idarticulo,
                        cantidad = c.cantidad,
                        precio = c.precio,
                        descuento = c.descuento,
                        lineNum = c.lineNum
                    });
                    //foreach (var c in model.detalles)
                    //{
                    //    var stock = _context.SucursalArituclo.Where(a => a.IdArticulo == c.idarticulo && a.IdSucursal == model.idsucursal).FirstOrDefault();
                    //    if (c.cantidad > stock.Stock)
                    //    {
                    //        mensajeError += "El articulo " + c.articulo + " supera la cantidad de stock \n";
                    //        transaction.Rollback();

                    //    }


                    //    stock.Stock = stock.Stock - c.cantidad;

                    // decimal utilidad=0;
                    model.detalles.ForEach(c =>
                    {
                        var articulo = _context.Articulos.Where(a => a.idarticulo == c.idarticulo).FirstOrDefault();
                        var precio_compra = articulo.precio_compra * c.cantidad;
                        utillidad += (c.precio * c.cantidad - c.descuento) - precio_compra;

                        var stock = _context.SucursalArituclo.Where(a => a.IdArticulo == c.idarticulo && a.IdSucursal == model.idsucursal).FirstOrDefault();
                        if (c.cantidad > stock.Stock)
                        {
                            mensajeError += "El articulo " + c.articulo + " supera la cantidad de stock \n";
                            transaction.Rollback();

                        }


                        stock.Stock = stock.Stock - c.cantidad;

                    });
                    venta.utilidad = utillidad;
                    // _context.Ventas.Add(venta);
                    await _context.SaveChangesAsync();
                    _context.DetallesVentas.AddRange(model.detalles.Select(c =>
                    new DetalleVenta
                    {
                        idventa = venta.idventa,
                        idarticulo = c.idarticulo,
                        cantidad = c.cantidad,
                        precio = c.precio,
                        descuento = c.descuento,
                        lineNum = c.lineNum
                    }));

                    await _context.SaveChangesAsync();
                    transaction.Commit();

                    return Ok(new VentasDto
                    {
                        Id_Venta = venta.idventa,
                        codigoFactura = venta.CodigoFactura

                    });

                }
                catch (Exception ex)
                {

                    if (mensajeError.Length > 0)
                    {
                        return BadRequest(new ErrorViewModel
                        {
                            ok = true,
                            message = mensajeError

                        });
                    }
                    else
                    {
                        return BadRequest();
                    }

                    transaction.Rollback();
                }
            }


        }

        // PUT: api/Ventas/Anular/1
        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpPut("[action]/{id}/{sucursalId}")]
        //  [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular([FromRoute] int id, int sucursalId)
        {

            if (id <= 0)
            {
                return BadRequest();
            }

            var venta = await _context.Ventas.Include(c => c.detalles).FirstOrDefaultAsync(v => v.idventa == id);

            if (venta == null)
            {
                return NotFound();
            }

            if (venta.estado.Equals("Anulado"))
            {
                return BadRequest();
            }

            venta.estado = "Anulado";

            try
            {
                await _context.SaveChangesAsync();
                // Inicio de código para devolver stock
                // 1. Obtenemos los detalles
                var detalle = await _context.DetallesVentas.Include(a => a.articulo).Where(d => d.idventa == id).ToListAsync();
                // no se usa var top = _context.Ventas.GroupBy(c => c.idusuario);
                //2. Recorremos los detalles
                foreach (var det in detalle)
                {
                    //Obtenemos el artículo del detalle actual
                    var articulo = await _context.Articulos.FirstOrDefaultAsync(a => a.idarticulo == det.articulo.idarticulo);
                    var stock = await _context.SucursalArituclo.Where(c => c.IdArticulo == articulo.idarticulo && c.IdSucursal == sucursalId).FirstOrDefaultAsync();
                    //actualizamos el stock

                    stock.Stock = stock.Stock + det.cantidad;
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

        private bool VentaExists(int id)
        {
            return _context.Ventas.Any(e => e.idventa == id);
        }
    }
}