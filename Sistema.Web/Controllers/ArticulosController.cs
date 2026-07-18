using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Sistema.Datos;
using Sistema.Entidades.Almacen;
using Sistema.Web.Models.Almacen.Articulo;
using Sistema.Web.Models.Almacen.Traslado;
using Sistema.Web.Models.Error;

namespace Sistema.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticulosController : ControllerBase
    {
        private readonly DbContextSistema _context;

        public ArticulosController(DbContextSistema context)
        {
            _context = context;
        }

        // GET: api/Articulos/Listar
        /* [Authorize(Roles = "Almacenero,Administrador")]*/
        [HttpGet("[action]/{idCategory}")]
        public async Task<IEnumerable<ArticuloViewModel>> Listar([FromRoute] int idCategory)
        {
            try
            {
                if (idCategory == 0)
                {
                    var articulo = await _context.Articulos.
                         Include(a => a.categoria)
                         .Where(x => x.condicion)
                         .ToListAsync();
                    return articulo.Select(a => new ArticuloViewModel
                    {
                        idarticulo = a.idarticulo,
                        idcategoria = a.idcategoria,
                        categoria = a.categoria.nombre,
                        codigo = a.codigo,
                        nombre = a.nombre,
                        precio_compra = a.precio_compra,
                        precio_venta = a.precio_venta,
                        descripcion = a.descripcion,
                        condicion = a.condicion,
                        fecha_hora = a.fecha_hora

                    });

                }
                else
                {
                    var articulo = await _context.Articulos.
                       Include(a => a.categoria)
                       .Where(x => x.condicion && x.idcategoria == idCategory)
                       .ToListAsync();
                    return articulo.Select(a => new ArticuloViewModel
                    {
                        idarticulo = a.idarticulo,
                        idcategoria = a.idcategoria,
                        categoria = a.categoria.nombre,
                        codigo = a.codigo,
                        nombre = a.nombre,
                        precio_compra = a.precio_compra,
                        precio_venta = a.precio_venta,
                        descripcion = a.descripcion,
                        condicion = a.condicion,
                        fecha_hora = a.fecha_hora

                    });
                }
            }
            catch (Exception ex)
            {

                throw;
            }


        }

        // ---------------------------------------------------------------
        // GET api/articulos/buscar?idCategoria=2&codigo=2005&nombre=camisa&pagina=1&porPagina=20
        // Busqueda paginada de alto rendimiento — filtro y proyeccion en SQL
        // Devuelve el mismo shape de ArticuloViewModel para compatibilidad con el frontend
        // ---------------------------------------------------------------
        [HttpGet("[action]")]
        public async Task<IActionResult> Buscar(
            [FromQuery] int idCategoria = 0,
            [FromQuery] string codigo = null,
            [FromQuery] string nombre = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int porPagina = 20)
        {
            if (pagina < 1) pagina = 1;
            if (porPagina < 1 || porPagina > 200) porPagina = 20;

            var query = _context.Articulos
                .Where(a => a.condicion);

            if (idCategoria > 0)
                query = query.Where(a => a.idcategoria == idCategoria);

            if (!string.IsNullOrWhiteSpace(codigo))
                query = query.Where(a => a.codigo.Contains(codigo.Trim()));

            if (!string.IsNullOrWhiteSpace(nombre))
                query = query.Where(a => a.nombre.Contains(nombre.Trim()));

            var total = await query.CountAsync();

            var articulos = await query
                .OrderBy(a => a.nombre)
                .Skip((pagina - 1) * porPagina)
                .Take(porPagina)
                .Select(a => new ArticuloViewModel
                {
                    idarticulo    = a.idarticulo,
                    idcategoria   = a.idcategoria,
                    categoria     = a.categoria.nombre,
                    codigo        = a.codigo,
                    nombre        = a.nombre,
                    precio_compra = a.precio_compra,
                    precio_venta  = a.precio_venta,
                    descripcion   = a.descripcion,
                    condicion     = a.condicion,
                    fecha_hora    = a.fecha_hora
                })
                .ToListAsync();

            return Ok(new { total, pagina, porPagina, articulos });
        }

        [HttpGet("[action]")]
        public async Task<IEnumerable<ArticuloViewModel>> ListarMovil()
        {
            var articulo = await _context.Articulos.
                Include(a => a.categoria)
                .Take(100)
                .ToListAsync();




            return articulo.Select(a => new ArticuloViewModel
            {
                idarticulo = a.idarticulo,
                idcategoria = a.idcategoria,
                categoria = a.categoria.nombre,
                codigo = a.codigo,
                nombre = a.nombre,
                precio_compra = a.precio_compra,
                precio_venta = a.precio_venta,
                descripcion = a.descripcion,
                condicion = a.condicion,

            });


        }

        [HttpGet("[action]/{texto}")]
        public async Task<IEnumerable<ArticuloViewModel>> BuscarArticulo([FromRoute] string texto)
        {
            var articulo = await _context.Articulos.
                Include(a => a.categoria)
                .Where(a=> a.nombre.ToLower().Contains(texto.ToLower()))
                .Take(10)
                .ToListAsync();

            return articulo.Select(a => new ArticuloViewModel
            {
                idarticulo = a.idarticulo,
                idcategoria = a.idcategoria,
                categoria = a.categoria.nombre,
                codigo = a.codigo,
                nombre = a.nombre,
                precio_compra = a.precio_compra,
                precio_venta = a.precio_venta,
                descripcion = a.descripcion,
                condicion = a.condicion,

            });


        }
        [HttpGet("[action]")]
        public async Task<IEnumerable<TrasladoViewModel>> ListarTraslados()
        {
            var Traslados = await _context.Traslado.
                Include(a => a.Usuario)
                .Include(a => a.IdSucursalEntrada)
                .Include(a => a.IdSucursalSalida)
                .Select(a => new TrasladoViewModel
                {
                    Id = a.IdTraslado,
                    UsuarioId = a.IdUsuario,
                    SucursalEntrada = a.Entrada.nombre,
                    SucursalSalida = a.Salida.nombre,
                    IdSucursalEntrada = a.IdSucursalEntrada,
                    Fecha = a.Fecha,
                    IdSucursalSalida = a.IdSucursalSalida,
                    UserName = a.Usuario.nombre,
                    estado = a.Estado,
                    consecutivo = a.consecutivoTraslado,
                    EsVenta = a.Entrada.EsVenta

                })
                .OrderByDescending(x => x.Id)
                .ToListAsync();


            return Traslados;

        }
        [HttpGet("[action]/{IdTraslado}")]
        public async Task<IEnumerable<ListarDetalleTrasladoViewModel>> ListarDetalleTraslado([FromRoute] int IdTraslado)
        {
            var detalle = await _context.DetalleTraslados.
                 Include(d => d.Articulo)
                .Where(c => c.IdTraslado == IdTraslado)
                .ToListAsync();


            //return new ListarDetalleTrasladoViewModel
            //{
            //    ArticuloId = detalle.IdArticulo,
            //    NombreArticulo = detalle.Articulo.nombre,
            //    Cantidad = detalle.Cantidad,
            //    Id = detalle.Id,
            //    TrasladoId = IdTraslado

            //};
            return detalle.Select(d => new ListarDetalleTrasladoViewModel
            {
                ArticuloId = d.IdArticulo,
                NombreArticulo = d.Articulo.nombre,
                Cantidad = d.Cantidad,
                Id = d.Id,
                PrecioVenta = d.Articulo.precio_venta,
                TrasladoId = IdTraslado
            });

        }
        // GET: api/Articulos/Surcursal
        /*  [Authorize(Roles = "Almacenero,Administrador")]*/
        [HttpGet("[action]")]
        public async Task<IEnumerable<SucursalDto>> Sucursal()
        {
            var Sucursales = await _context.Sucursal.ToListAsync();

            return Sucursales.Select(a => new SucursalDto
            {
                Id = a.idSucursal,
                Name = a.nombre
            });

        }
        // GET: api/Articulos/Listar
        /*  [Authorize(Roles = "Almacenero,Administrador")]*/
        [HttpGet("[action]/{id}")]
        public async Task<IEnumerable<ArticuloViewModel>> ListarPorSucursal(int id)
        {

            try
            {
                var articulos = await _context.SucursalArituclo.
                 Include(a => a.Articulo)
                 .Include(a => a.Articulo.categoria)
                 .Where(a => a.IdSucursal == (id == 0 ? a.IdSucursal : id))
                 .Select(a => new ArticuloViewModel
                 {
                     idarticulo = a.Articulo.idarticulo,
                     idcategoria = a.Articulo.idcategoria,
                     categoria = a.Articulo.categoria.nombre,
                     codigo = a.Articulo.codigo,
                     nombre = a.Articulo.nombre,
                     precio_compra = a.Articulo.precio_compra,
                     precio_venta = a.Articulo.precio_venta,
                     descripcion = a.Articulo.descripcion,
                     condicion = a.Articulo.condicion,

                 })
                 .ToListAsync();



                articulos.ForEach(c => c.stocks = _context.SucursalArituclo.Where(a => a.IdArticulo == c.idarticulo)
                .Select(z => new StockDto
                {
                    Id = z.Id,
                    stock = z.Stock,
                    sucursal = z.Sucursal.nombre
                }).ToList());

                return articulos;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        // GET: api/Articulos/Listar
        /*  [Authorize(Roles = "Almacenero,Administrador")]*/
        [HttpGet("[action]/{id}")]
        public async Task<IEnumerable<StockDto>> ListarStockPorArticulo(int id)
        {

            try
            {
                var Stocks = _context.SucursalArituclo
                    .Where(c => c.IdArticulo == id)
                     .Select(z => new StockDto
                     {
                         Id = z.Id,
                         stock = z.Stock,
                         sucursal = z.Sucursal.nombre
                     }).ToList();

                return Stocks;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        [HttpGet("[action]/{id}")]
        public async Task<ActionResult<ArticuloMovilViewModel>> ListarStockPorArticuloMovil(int id)
        {

            try
            {

                var Stocks = _context.SucursalArituclo
                   .Where(c => c.IdArticulo == id)
                    .Select(z => new StockDto
                    {
                        Id = z.Id,
                        stock = z.Stock,
                        sucursal = z.Sucursal.nombre
                    }).ToList();
                
                var a = _context.Articulos.Where(x => x.idarticulo == id).Include(x => x.categoria).FirstOrDefault();
                var articuloSelect = new ArticuloViewModel();
                articuloSelect.idarticulo = a.idarticulo;
                articuloSelect.idcategoria = a.idcategoria;
                articuloSelect.categoria = a.categoria.nombre;
                articuloSelect.codigo = a.codigo;
                articuloSelect.nombre = a.nombre;
                articuloSelect.precio_compra = a.precio_compra;
                articuloSelect.precio_venta = a.precio_venta;
                articuloSelect.descripcion = a.descripcion;
                articuloSelect.condicion = a.condicion;
                articuloSelect.stocks = null;
                return Ok(new ArticuloMovilViewModel
                {
                    Articulo = articuloSelect,
                    stocks = Stocks

                });
               

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        // GET: api/Articulos/Select
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]/{idSucursal}")]
        public async Task<IEnumerable<ArticuloViewModel>> Select([FromRoute] int idSucursal)
        {
            //var articulo = await _context.Articulos.Include(a => a.categoria)
            //    .Where(a => a.condicion == true)
            //    //.Where(a => a.stock > 0)
            //    .ToListAsync();

            var _articulo = await _context.SucursalArituclo
                .Include(a => a.Articulo)
                .Include(a => a.Articulo.categoria)
               .Where(a => a.Articulo.condicion == true)
               .Where(a => a.IdSucursal == idSucursal)
               .Where(a => a.Stock > 0)
               .ToListAsync();

            return _articulo.Select(a => new ArticuloViewModel
            {
                idarticulo = a.Articulo.idarticulo,
                idcategoria = a.Articulo.idcategoria,
                categoria = a.Articulo.categoria.nombre,
                codigo = a.Articulo.codigo,
                nombre = a.Articulo.nombre,
                precio_compra = a.Articulo.precio_compra,
                precio_venta = a.Articulo.precio_venta,
                descripcion = a.Articulo.descripcion,
                stock = a.Stock,
                // condicion = a.condicion,

            });

        }


        // GET: api/Articulos/SelectAgotado
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]/{idSucursal}")]
        public async Task<IEnumerable<ArticuloViewModel>> SelectAgotado([FromRoute] int idSucursal)
        {
            //var articulo = await _context.Articulos.Include(a => a.categoria)
            //    .Where(a => a.condicion == true)
            //    //.Where(a => a.stock > 0)
            //    .ToListAsync();

            var _articulo = await _context.SucursalArituclo
                .Include(a => a.Articulo)
                .Include(a => a.Articulo.categoria)
               .Where(a => a.Articulo.condicion == true)
               .Where(a => a.IdSucursal == idSucursal)
               .Where(a => a.Stock <= 0)
               .ToListAsync();

            return _articulo.Select(a => new ArticuloViewModel
            {
                idarticulo = a.Articulo.idarticulo,
                idcategoria = a.Articulo.idcategoria,
                categoria = a.Articulo.categoria.nombre,
                codigo = a.Articulo.codigo,
                nombre = a.Articulo.nombre,
                precio_compra = a.Articulo.precio_compra,
                precio_venta = a.Articulo.precio_venta,
                descripcion = a.Articulo.descripcion,
                stock = a.Stock,
                // condicion = a.condicion,

            });

        }
        // GET: api/Articulos/ListarIngreso/texto
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]/{texto}")]
        public async Task<IEnumerable<ArticuloViewModel>> ListarIngreso([FromRoute] string texto)
        {
            var articulo = await _context.Articulos.Include(a => a.categoria)
                .Where(a => a.nombre.Contains(texto))
                .Where(a => a.condicion == true)
                .ToListAsync();

            return articulo.Select(a => new ArticuloViewModel
            {
                idarticulo = a.idarticulo,
                idcategoria = a.idcategoria,
                categoria = a.categoria.nombre,
                codigo = a.codigo,
                nombre = a.nombre,
                precio_venta = a.precio_venta,
                descripcion = a.descripcion,
                condicion = a.condicion,
                precio_compra = a.precio_compra
            });

        }

        // GET: api/Articulos/ListarVenta/texto
      //  [Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]/{texto}/{idsucursal}")]
        public async Task<IEnumerable<ArticuloViewModel>> ListarVenta([FromRoute] string texto, int IdSucursal)
        {
            //var articulo = await _context.Articulos.Include(a => a.categoria)
            //    .Where(a => a.nombre.Contains(texto))
            //    .Where(a => a.condicion == true)
            //    //  .Where(a => a.stock > 0)
            //    .ToListAsync();



            //return articulo.Select(a => new ArticuloViewModel
            //{
            //    idarticulo = a.idarticulo,
            //    idcategoria = a.idcategoria,
            //    categoria = a.categoria.nombre,
            //    codigo = a.codigo,
            //    nombre = a.nombre,
            //    precio_venta = a.precio_venta,
            //    descripcion = a.descripcion,
            //    condicion = a.condicion,
            //    precio_compra = a.precio_compra
            //});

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
                    precio_venta = a.Articulo.precio_venta,
                    descripcion = a.Articulo.descripcion,
                    condicion = a.Articulo.condicion,
                    stock = a.Stock

                })
                //.SingleOrDefaultAsync(a => a.nombre.Contains(texto));
                .ToListAsync();

            // articulo.stocks = _context.SucursalArituclo.Where(a => a.IdArticulo == articulo.idarticulo && a.IdSucursal == IdSucursal)
            //.Select(z => new StockDto
            //{
            //    Id = z.Id,
            //    stock = z.Stock,
            //    sucursal = z.Sucursal.nombre
            //}).ToList();

            return articulo;

        }
        /* [Authorize(Roles = "Vendedor,Administrador")]*/
        [HttpGet("[action]/{texto}/{IdSucursal}")]
        public async Task<IEnumerable<ArticuloViewModel>> ListarTrasladoSucursal([FromRoute] string texto, int IdSucursal)
        {
            //var articulos = await _context.Articulos.Include(a => a.categoria)
            //    .Where(a => a.nombre.ToLower().Contains(texto.ToLower()))
            //    .Where(a => a.condicion == true).
            //     Select(a => new ArticuloViewModel
            //    {
            //        idarticulo = a.idarticulo,
            //        idcategoria = a.idcategoria,
            //        categoria = a.categoria.nombre,
            //        codigo = a.codigo,
            //        nombre = a.nombre,
            //        precio_venta = a.precio_venta,
            //        descripcion = a.descripcion,
            //        condicion = a.condicion,
            //        precio_compra = a.precio_compra
            //    })
            //    //  .Where(a => a.stock > 0)
            //    .ToListAsync();

            // articulos.ForEach(c => c.stocks = _context.SucursalArituclo.Where(a => a.IdArticulo == c.idarticulo && a.IdSucursal == IdSucursal)
            //   .Select(z => new StockDto
            //   {
            //       Id = z.Id,
            //       stock = z.Stock,
            //       sucursal = z.Sucursal.nombre
            //   }).ToList());
            var articulos = await _context.SucursalArituclo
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
                    precio_venta = a.Articulo.precio_venta,
                    descripcion = a.Articulo.descripcion,
                    condicion = a.Articulo.condicion,
                    stock = a.Stock

                })
                //.SingleOrDefaultAsync(a => a.nombre.Contains(texto));
                .ToListAsync();




            return articulos;

        }



        // GET: api/Articulos/Mostrar/1
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Mostrar([FromRoute] int id)
        {

            var articulo = await _context.Articulos.Include(a => a.categoria).
                SingleOrDefaultAsync(a => a.idarticulo == id);

            if (articulo == null)
            {
                return NotFound();
            }

            return Ok(new ArticuloViewModel
            {
                idarticulo = articulo.idarticulo,
                idcategoria = articulo.idcategoria,
                categoria = articulo.categoria.nombre,
                codigo = articulo.codigo,
                nombre = articulo.nombre,
                descripcion = articulo.descripcion,
                precio_venta = articulo.precio_venta,
                condicion = articulo.condicion,
                precio_compra = articulo.precio_compra
            });
        }

        // GET: api/Articulos/BuscarCodigoIngreso/12345678
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]/{codigo}")]
        public async Task<IActionResult> BuscarCodigoIngreso([FromRoute] string codigo)
        {

            var articulo = await _context.Articulos.Include(a => a.categoria)
                .Where(a => a.condicion == true).
                SingleOrDefaultAsync(a => a.codigo == codigo);

            if (articulo == null)
            {
                return NotFound();
            }

            return Ok(new ArticuloViewModel
            {
                idarticulo = articulo.idarticulo,
                idcategoria = articulo.idcategoria,
                categoria = articulo.categoria.nombre,
                codigo = articulo.codigo,
                nombre = articulo.nombre,
                descripcion = articulo.descripcion,
                precio_venta = articulo.precio_venta,
                condicion = articulo.condicion,
                precio_compra = articulo.precio_compra
            });
        }
        // GET: api/Articulos/BuscarCodigoIngreso/12345678
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]/{codigo}/{idSucursal}")]
        public async Task<IActionResult> BuscarCodigoIngresoSucursal([FromRoute] string codigo, int IdSucursal)
        {
            var articulo = await _context.SucursalArituclo
                 .Include(a => a.Articulo)
                 .Include(a => a.Articulo.categoria)
                 .Where(a => a.IdSucursal == IdSucursal)
                 .Select(a => new ArticuloViewModel
                 {
                     idarticulo = a.Articulo.idarticulo,
                     idcategoria = a.Articulo.idcategoria,
                     categoria = a.Articulo.categoria.nombre,
                     codigo = a.Articulo.codigo,
                     nombre = a.Articulo.nombre,
                     precio_compra = a.Articulo.precio_compra,
                     precio_venta = a.Articulo.precio_venta,
                     descripcion = a.Articulo.descripcion,
                     condicion = a.Articulo.condicion,

                 })
                .SingleOrDefaultAsync(a => a.codigo == codigo);
            articulo.stocks = _context.SucursalArituclo.Where(a => a.IdArticulo == articulo.idarticulo && a.IdSucursal == IdSucursal)
           .Select(z => new StockDto
           {
               Id = z.Id,
               stock = z.Stock,
               sucursal = z.Sucursal.nombre
           }).ToList();




            if (articulo == null)
            {
                return NotFound();
            }

            return Ok(articulo);
        }

        // GET: api/Articulos/BuscarCodigoVenta/12345678
       // [Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]/{codigo}/{IdSucursal}")]
        public async Task<IActionResult> BuscarCodigoVenta([FromRoute] string codigo, int IdSucursal)
        {

            //var articulo = await _context.Articulos.Include(a => a.categoria)
            //    .Where(a => a.condicion == true)
            //  //  .Where(a => a.stock > 0)
            //    .SingleOrDefaultAsync(a => a.codigo == codigo);

            //if (articulo == null)
            //{
            //    return NotFound();
            //}

            //return Ok(new ArticuloViewModel
            //{
            //    idarticulo = articulo.idarticulo,
            //    idcategoria = articulo.idcategoria,
            //    categoria = articulo.categoria.nombre,
            //    codigo = articulo.codigo,
            //    nombre = articulo.nombre,
            //    descripcion = articulo.descripcion,
            //    precio_venta = articulo.precio_venta,
            //    condicion = articulo.condicion,
            //    precio_compra = articulo.precio_compra
            //});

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
                precio_venta = articulo.Articulo.precio_venta,
                condicion = articulo.Articulo.condicion,
                precio_compra = articulo.Articulo.precio_compra,
                stock = articulo.Stock
            });
        }


        // PUT: api/Articulos/Actualizar
        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpPut("[action]")]
        public async Task<IActionResult> Actualizar([FromBody] ActualizarViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (model.idarticulo <= 0)
            {
                return BadRequest();
            }

            string newCode = Regex.Replace(model.codigo.ToUpper(), @"[^a-zA-Z0-9-]", ""); // Elimina todo lo que no sea alfanumérico o guión
            var article = _context.Articulos.Where(x => x.idarticulo != model.idarticulo && x.codigo.Trim().ToUpper().Equals(model.codigo.Trim().ToUpper()) && x.condicion).FirstOrDefault();

            if (article != null)
            {
                return BadRequest("El articulo con codigo " + model.codigo + " ya existe"); ;
            }

            var articulo = await _context.Articulos.FirstOrDefaultAsync(a => a.idarticulo == model.idarticulo);

            if (articulo == null)
            {
                return NotFound();
            }

            articulo.idcategoria = model.idcategoria;
            articulo.codigo = newCode;
            articulo.nombre = model.nombre;
            articulo.precio_venta = model.precio_venta;
            //  articulo.stock = model.stock;
            articulo.descripcion = model.descripcion;
            articulo.precio_compra = model.precio_compra;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Guardar Excepción
                return BadRequest();
            }

            return Ok();
        }

        // POST: api/Articulos/Crear
        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpPost("[action]")]
        public async Task<IActionResult> Crear([FromBody] CrearViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string newCode = Regex.Replace(model.codigo.ToUpper(), @"[^a-zA-Z0-9-]", ""); // Elimina todo lo que no sea alfanumérico o guión
            var article = _context.Articulos.Where(x => x.codigo.Trim().ToUpper().Equals(model.codigo.Trim().ToUpper()) && x.condicion).FirstOrDefault();

            if (article != null)
            {
                return BadRequest("El articulo con codigo " + model.codigo + " ya existe"); ;
            }

            Articulo articulo = new Articulo
            {
                idcategoria = model.idcategoria,
                codigo = newCode,
                nombre = model.nombre,
                precio_venta = model.precio_venta,
                //   stock = model.stock,
                descripcion = model.descripcion,
                precio_compra = model.precio_compra,
                fecha_hora = DateTime.Now,
                 condicion = true
            };

            _context.Articulos.Add(articulo);
            await _context.SaveChangesAsync();

            var sucursales = _context.Sucursal.ToList();
            sucursales.ForEach(c =>
            {
                _context.SucursalArituclo.Add(new SucursalArticulo
                {
                    IdArticulo = articulo.idarticulo,
                    IdSucursal = c.idSucursal,
                    Stock = 0
                });

            });
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest();
            }

            return Ok();
        }

        // PUT: api/Articulos/Desactivar/1
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPut("[action]/{id}")]
        public async Task<IActionResult> Desactivar([FromRoute] int id)
        {

            if (id <= 0)
            {
                return BadRequest();
            }

            var articulo = await _context.Articulos.FirstOrDefaultAsync(a => a.idarticulo == id);

            if (articulo == null)
            {
                return NotFound();
            }

            articulo.condicion = false;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Guardar Excepción
                return BadRequest();
            }

            return Ok();
        }

        // PUT: api/Articulos/Activar/1
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPut("[action]/{id}")]
        public async Task<IActionResult> Activar([FromRoute] int id)
        {

            if (id <= 0)
            {
                return BadRequest();
            }

            var articulo = await _context.Articulos.FirstOrDefaultAsync(a => a.idarticulo == id);

            if (articulo == null)
            {
                return NotFound();
            }

            articulo.condicion = true;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Guardar Excepción
                return BadRequest();
            }

            return Ok();
        }
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPut("[action]/{id}")]
        public async Task<IActionResult> Traslado([FromRoute] int id)
        {

            if (id <= 0)
            {
                return BadRequest();
            }

            var articulo = await _context.Articulos.FirstOrDefaultAsync(a => a.idarticulo == id);

            if (articulo == null)
            {
                return NotFound();
            }

            articulo.condicion = true;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Guardar Excepción
                return BadRequest();
            }

            return Ok();
        }
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPut("[action]/{id}/{sucursal}/{stock}")]
        public async Task<IActionResult> ActualizarStock([FromRoute] int id, [FromRoute] int sucursalOrigen, [FromRoute] int stock, [FromRoute] int sucursalDestino)
        {

            if (id <= 0)
            {
                return BadRequest();
            }

            var articulo = await _context.Articulos.FirstOrDefaultAsync(a => a.idarticulo == id);

            if (articulo == null)
            {
                return NotFound();
            }

            articulo.condicion = true;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Guardar Excepción
                return BadRequest();
            }

            return Ok();
        }
        //[Authorize(Roles = "Administrador")]
        [HttpPost("[action]")]
        public async Task<IActionResult> InsertarTraslado([FromBody] TrasladoViewModel model)
        {
            var mensajeError = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            using (IDbContextTransaction transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    string Codigo = (_context.Traslado.Select(x => x.IdTraslado).Count() + 1).ToString("TR-00000");
                    var nt = new Traslado
                    {
                        IdSucursalEntrada = model.IdSucursalEntrada,
                        IdSucursalSalida = model.IdSucursalSalida,
                        IdUsuario = model.UsuarioId,
                        Fecha = DateTime.Now,
                        Estado = "Realizado",
                        consecutivoTraslado = Codigo
                    };
                    _context.Traslado.Add(nt);
                    //_context.SaveChanges();
                    //model.DetalleTraslado.ForEach(c =>
                    //{
                    foreach (var c in model.DetalleTraslado)
                    {


                        _context.DetalleTraslados.Add(new DetalleTraslado
                        {
                            IdArticulo = c.IdArticulo,
                            Cantidad = c.Cantidad,
                            IdTraslado = nt.IdTraslado


                        });

                        //actualizando Stock
                        var salida = _context.SucursalArituclo.Where(a => a.IdArticulo == c.IdArticulo && a.IdSucursal == nt.IdSucursalSalida).FirstOrDefault();
                        if (salida != null)
                        {
                            if (salida.Stock >= c.Cantidad)
                            {
                                var entrada = _context.SucursalArituclo.Where(a => a.IdArticulo == c.IdArticulo && a.IdSucursal == nt.IdSucursalEntrada).FirstOrDefault();
                                if (entrada == null)
                                {
                                    _context.SucursalArituclo.Add(new SucursalArticulo
                                    {
                                        IdArticulo = c.IdArticulo,
                                        IdSucursal = nt.IdSucursalEntrada,
                                        Stock = c.Cantidad
                                    });
                                    salida.Stock = (salida.Stock - c.Cantidad);
                                    _context.SaveChanges();
                                }
                                else
                                {

                                    _context.SucursalArituclo.Where(a => a.IdArticulo == c.IdArticulo && a.IdSucursal == nt.IdSucursalEntrada).FirstOrDefault().Stock = (c.Cantidad + entrada.Stock);

                                    _context.SucursalArituclo.Where(a => a.IdArticulo == c.IdArticulo && a.IdSucursal == nt.IdSucursalSalida).FirstOrDefault().Stock = (salida.Stock - c.Cantidad);
                                    _context.SaveChanges();

                                }

                            }
                            else
                            {
                                var articulo = _context.Articulos.FirstOrDefault(x => x.idarticulo == c.IdArticulo);
                                mensajeError += "El articulo " + articulo.nombre + " solo cuenta con una cantidad de stock de " + salida.Stock + " y la cantidad que desea trasladar es de " + c.Cantidad + "\n";
                                transaction.Rollback();
                            }
                        }
                    }

                    transaction.Commit();

                    //});
                }
                catch (Exception ex)
                {
                    // transaction.Rollback();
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

                }
            }



            return Ok(new ErrorViewModel
            {
                ok = false,
                message = "Traslado realizado correctamente"

            });

        }

        //[Authorize(Roles = "Vendedor,Administrador")]
        [HttpPut("[action]/{idTraslado}")]
        /* [ValidateAntiForgeryToken]*/
        public async Task<IActionResult> AnularTraslado([FromRoute] int idTraslado)
        {

            using (IDbContextTransaction transaction = _context.Database.BeginTransaction())
            {
                if (idTraslado <= 0)
                {
                    return BadRequest("El traslado no existe");
                }

                var traslado = await _context.Traslado.Include(c => c.DetalleTraslado).FirstOrDefaultAsync(v => v.IdTraslado == idTraslado);

                if (traslado == null)
                {
                    return NotFound("El traslado no existe");
                }

                if (traslado.Estado.Equals("Anulado"))
                {
                    return Ok();
                }

                traslado.Estado = "Anulado";

                try
                {
                    await _context.SaveChangesAsync();
                    // Inicio de código para devolver stock
                    // 1. Obtenemos los detalles
                    //  var detalle = await _context.DetalleTraslados.Include(a => a.IdArticulo).Where(d => d.IdTraslado == idTraslado).ToListAsync();
                    var detalle = await _context.DetalleTraslados.Where(d => d.IdTraslado == idTraslado).ToListAsync();
                    // no se usa var top = _context.Ventas.GroupBy(c => c.idusuario);
                    //2. Recorremos los detalles
                    foreach (var det in detalle)
                    {
                        //Obtenemos el artículo del detalle actual

                        var stockSalida = await _context.SucursalArituclo.Where(c => c.IdArticulo == det.IdArticulo && traslado.IdSucursalSalida == c.IdSucursal).FirstOrDefaultAsync();
                        var stockEntrada = await _context.SucursalArituclo.Where(c => c.IdArticulo == det.IdArticulo && traslado.IdSucursalEntrada == c.IdSucursal).FirstOrDefaultAsync();
                        //actualizamos el stock

                        stockSalida.Stock = stockSalida.Stock + det.Cantidad;
                        stockEntrada.Stock = stockEntrada.Stock - det.Cantidad;
                        //Guardamos los cambios
                        await _context.SaveChangesAsync();
                    }
                    // Fin del código para devolver stock
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Guardar Excepción
                    transaction.Rollback();
                    return BadRequest();
                }

                transaction.Commit();
                return Ok();
            }
        }
        [HttpGet("[action]/{idArticulo}")]
        public async Task<IEnumerable<Object>> ListarArticulosFacturados([FromRoute] int idArticulo)
        {
            try
            {
                var resultado = from u in _context.Usuarios
                                join v in _context.Ventas on u.idusuario equals v.idusuario
                                join dv in _context.DetallesVentas on v.idventa equals dv.idventa
                                join a in _context.Articulos on dv.idarticulo equals a.idarticulo
                                join s in _context.Sucursal on v.IdSucursal equals s.idSucursal
                                where v.estado != "Anulado" && a.idarticulo == idArticulo
                                orderby v.fecha_hora descending
                                select new
                                {
                                    UsuarioNombre = u.nombre,
                                    ArticuloNombre = a.nombre,
                                    ArticuloCodigo = a.codigo,
                                    VentaCodigoFactura = v.CodigoFactura,
                                    SucursalNombre = s.nombre,
                                    DetalleVentaCantidad = dv.cantidad,
                                    DetalleVentaDescuento = dv.descuento,
                                    Subtotal = dv.cantidad * a.precio_venta,
                                    Total = (dv.cantidad * a.precio_venta) - dv.descuento,
                                    FechaHora = v.fecha_hora
                                };

                return resultado;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpGet("[action]/{idArticulo}")]
        public async Task<IEnumerable<Object>> ListarArticulosTrasladados([FromRoute] int idArticulo)
        {
            try
            {
                var query = from DT in _context.DetalleTraslados
                            join T in _context.Traslado on DT.IdTraslado equals T.IdTraslado
                            join A in _context.Articulos on DT.IdArticulo equals A.idarticulo
                            join u in _context.Usuarios on T.IdUsuario equals u.idusuario
                            join S1 in _context.Sucursal on T.IdSucursalSalida equals S1.idSucursal
                            join S2 in _context.Sucursal on T.IdSucursalEntrada equals S2.idSucursal
                            where DT.IdArticulo == idArticulo
                            orderby T.Fecha descending
                            select new
                            {
                                T.consecutivoTraslado,
                                T.Estado,
                                CodigoProducto = A.codigo,
                                NombreProducto = A.nombre,
                                DT.Cantidad,
                                Fecha = T.Fecha.Date,
                                Usuario = u.nombre,
                                SucursalOrigen = S1.nombre,
                                SucursalDestino = S2.nombre
                            };

                return query;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpGet("[action]/{idArticulo}")]
        public async Task<IEnumerable<Object>> ListarArticulosCompras([FromRoute] int idArticulo)
        {
            try
            {
                var query = from DI in _context.DetallesIngresos
                            join I in _context.Ingresos on DI.idingreso equals I.idingreso
                            join A in _context.Articulos on DI.idarticulo equals A.idarticulo
                            join u in _context.Usuarios on I.idusuario equals u.idusuario
                            where DI.idarticulo == idArticulo
                            orderby I.fecha_hora descending

                            select new
                            {
                                I.num_comprobante,
                                I.estado,
                                CodigoProducto = A.codigo,
                                NombreProducto = A.nombre,
                                DI.cantidad,
                                Fecha = I.fecha_hora.Date,
                                Usuario = u.nombre,
                                Bodega = "Bodega Principal"
                            };

                return query;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        [HttpGet("[action]/{idCategoria}")]
        public async Task<IEnumerable<object>> InventarioPorCategoria([FromRoute] int idCategoria)
        {
            try
            {
                var sucursales = await _context.Sucursal
                    .Select(s => s.idSucursal)
                    .ToListAsync();

                var raw = await _context.Articulos
                    .Where(a => a.condicion == true && a.idcategoria == idCategoria)
                    .Join(_context.SucursalArituclo,
                          a => a.idarticulo,
                          sa => sa.IdArticulo,
                          (a, sa) => new { a, sa })
                    .Join(_context.Categorias,
                          asa => asa.a.idcategoria,
                          c => c.idcategoria,
                          (asa, c) => new { asa, c })
                    .Join(_context.Sucursal,
                          asac => asac.asa.sa.IdSucursal,
                          s => s.idSucursal,
                          (asac, s) => new
                          {
                              ArticuloId = asac.asa.a.idarticulo,
                              Nombre = asac.asa.a.nombre,
                              Codigo = asac.asa.a.codigo,
                              Precio = asac.asa.a.precio_venta,
                              PrecioCompra = asac.asa.a.precio_compra,
                              Categoria = asac.c.nombre,
                              IdSucursal = s.idSucursal,
                              Stock = (asac.asa.sa.Stock == null ? 0 : asac.asa.sa.Stock) 
                  })
                    .ToListAsync();

                var resultado = raw
                    .GroupBy(r => new
                    {
                        r.ArticuloId,
                        r.Nombre,
                        r.Codigo,
                        r.Precio,
                        r.PrecioCompra,
                        r.Categoria
                    })
                    .Select(g =>
                    {
                var totalesPorSucursal = sucursales.ToDictionary(
                            id => id.ToString(),
                            id => (object)(g.FirstOrDefault(x => x.IdSucursal == id)?.Stock ?? 0)
                        );

                var totalGeneral = g.Sum(x => x.Stock);

                var dict = new Dictionary<string, object>(totalesPorSucursal)
                        {
                            ["nombre"] = g.Key.Nombre,
                            ["codigo"] = g.Key.Codigo,
                            ["precio"] = g.Key.Precio,
                            ["preciocompra"] = g.Key.PrecioCompra,
                            ["categoria"] = g.Key.Categoria,
                            ["totalGeneral"] = totalGeneral
                        };

                        return (object)dict;
                    })
                    .ToList();

                return resultado;
            }
            catch (Exception ex)
            {
                throw;
            }
        }



        private bool ArticuloExists(int id)
        {
            return _context.Articulos.Any(e => e.idarticulo == id);
        }
    }
}