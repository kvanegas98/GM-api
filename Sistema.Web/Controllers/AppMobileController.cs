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
using Newtonsoft.Json;
using Remotion.Linq.Clauses;
using Remotion.Linq.Clauses.ResultOperators;
using Sistema.Datos;
using Sistema.Entidades.Ventas;
using Sistema.Entidades.Ventas.Credito;
using Sistema.Web.Models.Almacen.Articulo;
using Sistema.Web.Models.Error;
using Sistema.Web.Models.Ventas.Vendedor;
using Sistema.Web.Models.Ventas.Venta;

namespace Sistema.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppMobileController : ControllerBase
    {
        private readonly DbContextSistema _context;
        private decimal utillidad;

        public AppMobileController(DbContextSistema context)
        {
            _context = context;
        }


      //  [Authorize(Roles = "Vendedor,Administrador")]
        //  [HttpGet("[action]")]
        //public async Task<IEnumerable<VentaViewModel>> Listar()
        [HttpGet("[action]/{idVenta}")]
        public async Task<VentaMobileViewModel> ListarFactura([FromRoute] int idVenta)
        {

            try
            {
                var venta = await _context.Ventas
               .Include(v => v.usuario)
               .Include(v => v.persona)
               .Include(v => v.sucursal)
               .Where(x => x.idventa == idVenta)
               .FirstOrDefaultAsync();

                var detalles = await _context.DetallesVentas
                    .Include(v => v.articulo)
                    .Where(x => x.idventa == idVenta)
                    .ToListAsync();

                var ventaViewModel = new VentaViewModel();
                var detalleViewModel = new List<DetalleViewModel>();

                ventaViewModel.idventa = venta.idventa;
                ventaViewModel.idcliente = venta.idcliente;
                ventaViewModel.cliente = venta.idcliente == 49 ? venta.nombreCliente : venta.persona.nombre;
                ventaViewModel.sucursal = venta.sucursal.nombre;
                ventaViewModel.idsucursal = venta.sucursal.idSucursal;
                ventaViewModel.num_documento = venta.persona.num_documento;
                ventaViewModel.direccion = venta.persona.direccion;
                ventaViewModel.telefono = venta.persona.telefono;
                ventaViewModel.email = venta.persona.email;
                ventaViewModel.idusuario = venta.idusuario;
                ventaViewModel.usuario = venta.usuario.nombre;
                ventaViewModel.tipo_comprobante = venta.tipo_comprobante;
                ventaViewModel.CodigoFactura = venta.CodigoFactura;
                ventaViewModel.fecha_hora = venta.fecha_hora;
                ventaViewModel.impuesto = venta.impuesto;
                ventaViewModel.total = venta.total;
                ventaViewModel.subTotal = venta.total - venta.impuesto;
                ventaViewModel.nombreCliente = venta.nombreCliente;
                ventaViewModel.departamento = venta.departamento;
                ventaViewModel.estado = venta.estado;
                ventaViewModel._telefono = venta.telefono;
                ventaViewModel.utilidad = venta.utilidad;
                ventaViewModel.tipoenvio = venta.tipo_envio;
                ventaViewModel.tasaCambio = venta.tasaCambio;
                ventaViewModel.totalDolar = venta.totalDolar;


                detalles.Select(d => new DetalleViewModel
                {
                    idarticulo = d.idarticulo,
                    articulo = d.articulo.nombre,
                    cantidad = d.cantidad,
                    precio = d.precio,
                    descuento = d.descuento
                });

                foreach (var item in detalles)
                {
                    var detalle = new DetalleViewModel();
                    detalle.idarticulo = item.idarticulo;
                    detalle.articulo = item.articulo.nombre;
                    detalle.cantidad = item.cantidad;
                    detalle.precio = item.precio;
                    detalle.descuento = item.descuento;
                    detalleViewModel.Add(detalle);
                }

                var response = new VentaMobileViewModel
                {
                    venta = ventaViewModel,
                    detalles = detalleViewModel
                };

               

                return response;
            }
            catch (Exception ex)
            {

                throw;
            }
           

        }

        // GET: api/Articulos/ListarVenta/texto
        //  [Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]/{texto}/{idsucursal}")]
        public async Task<IEnumerable<ArticuloViewModel>> ListarVenta([FromRoute] string texto, int IdSucursal)
        {

            var aumentoMobile = await _context.ConfiguracionPrecioMobile.Where(x => x.activo).FirstOrDefaultAsync();
            var articulo = await _context.SucursalArituclo
                 .Include(a => a.Articulo)
                 .Include(a => a.Articulo.categoria)
                 .Where(a => a.IdSucursal == IdSucursal && a.Articulo.nombre.ToLower().Contains(texto.ToLower()))
                .Select(a => new ArticuloViewModel
                {
                    idarticulo = a.Articulo.idarticulo,
                    idcategoria = a.Articulo.idcategoria,
                    categoria = a.Articulo.categoria.nombre,
                    codigo = a.Articulo.codigo,
                    nombre = a.Articulo.nombre,
                    precio_compra = a.Articulo.precio_compra,
                    precio_venta = a.Articulo.precio_venta + aumentoMobile.aumento,
                    descripcion = a.Articulo.descripcion,
                    condicion = a.Articulo.condicion,
                    stock = a.Stock

                })
                .Take(15)
                .ToListAsync();


            return articulo;

        }
        // GET: api/Articulos/BuscarCodigoVenta/12345678
        // [Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]/{codigo}/{IdSucursal}")]
        public async Task<IActionResult> BuscarCodigoVenta([FromRoute] string codigo, int IdSucursal)
        {
            var aumentoMobile = await _context.ConfiguracionPrecioMobile.Where(x => x.activo).FirstOrDefaultAsync();

            var articulo = await _context.SucursalArituclo
              .Include(a => a.Articulo)
              .Include(a => a.Articulo.categoria)
              .Where(a => a.IdSucursal == IdSucursal && a.Articulo.condicion == true)
              .SingleOrDefaultAsync(a => a.Articulo.codigo == codigo);

            if (articulo == null)
            {
                return NotFound();
            }
            return Ok(new ArticuloViewModel
            {
                idarticulo = articulo.Articulo.idarticulo,
                idcategoria = articulo.Articulo.idcategoria,
                categoria = articulo.Articulo.categoria.nombre,
                codigo = articulo.Articulo.codigo,
                nombre = articulo.Articulo.nombre,
                descripcion = articulo.Articulo.descripcion,
                precio_venta = articulo.Articulo.precio_venta + aumentoMobile.aumento,
                condicion = articulo.Articulo.condicion,
                precio_compra = articulo.Articulo.precio_compra,
                stock = articulo.Stock
            });
        }


    }
}