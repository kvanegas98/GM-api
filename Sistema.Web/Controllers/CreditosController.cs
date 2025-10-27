using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema.Datos;
using Sistema.Entidades.Ventas;
using Sistema.Web.Models.Credito;
using Sistema.Web.Models.Ventas.Venta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreditosController : ControllerBase
    {
        private readonly DbContextSistema _context;

        public CreditosController(DbContextSistema context)
        {
            _context = context;
        }

        /*[Authorize(Roles = "Administrador")]*/
        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<CreditosDto>> Listar()
        {

            try
            {
                DateTime date_1 = new DateTime(2019, 02, 12);
                DateTime date_2 = new DateTime(2020, 04, 10);
                var pend = "PENDIENTE";
                var Creditos = await _context.Credito
               .Include(c => c.Abonos)
               .Include(c => c.Estado)
               .Include(c => c.Ventas)
               .Include(c => c.Persona)
               .Where(c => c.Id_Estado == 1)
                .Where(c => c.Ventas.Select(d => d.estado).Contains(pend))
               //.Where(c => c.Abonos.Select(d => d.Id_Credito == 1))

               // .Where(c => c.Abonos.Select(q => q.Id_Estado == 0

               .Select(c => new CreditosDto
               {
                   
                   Id_Credito = c.Id_Credito,
                   Id_Persona = c.Id_Persona,
                   NombreDeCliente = c.Persona.nombre,
                   TotalAPagar = c.Ventas.Where(x => x.estado == pend).Select(x => x.total).Sum(),
                  // DiasRestantes = (DateTime.Today - (DateTime)c.PrimerCredito.Value.Date).ToString(),
                 //  Dias = (DateTime.Today - (DateTime)c.PrimerCredito.Value.Date).Days,
                 
                   
                   //DiasRestantes = date_2.Subtract(date_1),
                //Jefrey
                // TotalAPagar = c.Ventas.Select(d => d.total).Sum(),
                // Abono = c.Abonos.Select(a => a != null && c.Id_Estado == 0).Count() != 0 ? c.Abonos.Sum(d => d.Monto) : 0,
                Abono = c.Abonos.Where(x => x.Id_Estado == 0).Select(x => x.Monto).Sum(),
                   Abonos = c.Abonos.Where(d => d.Id_Estado == 0)

                   .Select(d => new AbonoDto
                   {
                       Id_Abono = d.Id_Abono,
                       codigoAbono = d.CodigoAbono,
                       FechaPago = d.FechaDePago,
                       Id_Credito = d.Id_Credito,
                       Monto = d.Monto,
                       Usuario = d.Usuario.nombre
                   }).ToList(),
                   Ventas = c.Ventas.Where(d => d.estado.Equals("PENDIENTE"))
                      .Select(v => new VentasDto
                      {
                          Fecha = v.fecha_hora,
                          Id_Credito = v.IdCredito,
                          Id_Venta = v.idventa,
                          codigoFactura = v.CodigoFactura,
                          Total = v.total,
                          Usuario = v.usuario.nombre
                      }).ToList()
               }).ToListAsync();
               
                Creditos.ForEach(c =>
                {
                    c.Pendiente = c.TotalAPagar - c.Abono;
                   
                });



                
                return Creditos;
            }
            catch (Exception ex)
            {
                throw;
            }

        }


        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<AbonoFacturaDto>> ObtenerAbonos()
        {

            
            var Abonos = await _context.Abonos
                .Include(c => c.Credito.Ventas)
                .Include(c => c.Credito.Abonos)
                .Include(c => c.Venta)
                .Include(c => c.Venta.persona)
                //Kevin
               // .Where(c => c.Venta.estado.Equals("PENDIENTE"))
                //.Where(c  => c.Id_Estado == 0)
                //Kevin
                .Select(c => new AbonoFacturaDto
                {
                    IdAbono = c.Id_Abono,
                    IdCliente = c.Venta.idcliente,
                    IdUsuario = c.Id_Usuario,
                   // MontoAbonado = c.Credito.Abonos.Select(a => a != null).Count() != 0 ? c.Credito.Abonos.Sum(d => d.Monto) : 0,
                    MontoAbonado = c.Credito.Abonos.Where(a => a.Id_Estado == 0).Select(x => x.Monto).Sum(),
                    Fecha = c.FechaDePago,
                    Usuario = c.Usuario.nombre,
                    NombreCliente = c.Venta.persona.nombre,
                    MontoAbono = c.Monto,
                    Codigo = c.CodigoAbono,
                    Pendiente = c.MontoDebido,
                    IdEstado = c.Id_Estado,
                    //  DeudaInicial = c.Credito.Ventas.Sum(v => v.total),
                   // DeudaInicial = c.Venta.Where(x => x.estado == pend).Select(x => x.total).Sum(),
                    DeudaInicial = c.Credito.Ventas.Where(x => x.estado.Equals("PENDIENTE")).Select(x => x.total).Sum()
                }).ToListAsync();
            Abonos.ForEach(c => c.DeudaPendiente = c.DeudaInicial - c.MontoAbonado);
            return Abonos.OrderByDescending(c => c.Fecha);
                
            
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<AbonoFacturaDto>> ObtenerAbonosActivo()
        {


            var Abonos = await _context.Abonos
                .Include(c => c.Credito.Ventas)
                .Include(c => c.Credito.Abonos)
                .Include(c => c.Venta)
                .Include(c => c.Venta.persona)
                //Kevin
                // .Where(c => c.Venta.estado.Equals("PENDIENTE"))
                .Where(c  => c.Id_Estado == 0)
                //Kevin
                .Select(c => new AbonoFacturaDto
                {
                    IdAbono = c.Id_Abono,
                    IdCliente = c.Venta.idcliente,
                    IdUsuario = c.Id_Usuario,
                    // MontoAbonado = c.Credito.Abonos.Select(a => a != null).Count() != 0 ? c.Credito.Abonos.Sum(d => d.Monto) : 0,
                    MontoAbonado = c.Credito.Abonos.Where(a => a.Id_Estado == 0).Select(x => x.Monto).Sum(),
                    Fecha = c.FechaDePago,
                    Usuario = c.Usuario.nombre,
                    NombreCliente = c.Venta.persona.nombre,
                    MontoAbono = c.Monto,
                    Codigo = c.CodigoAbono,
                    Pendiente = c.MontoDebido,
                    IdEstado = c.Id_Estado,
                    //  DeudaInicial = c.Credito.Ventas.Sum(v => v.total),
                    // DeudaInicial = c.Venta.Where(x => x.estado == pend).Select(x => x.total).Sum(),
                  //  DeudaInicial = c.Credito.Ventas.Where(x => x.estado.Equals("PENDIENTE")).Select(x => x.total).Sum()
                    DeudaInicial = c.Credito.Ventas.Where(x => x.estado!= "Anulado").Select(x => x.total).Sum()

                }).ToListAsync();
            Abonos.ForEach(c => c.DeudaPendiente = c.DeudaInicial - c.MontoAbonado);
            return Abonos.OrderByDescending(c => c.Fecha);


        }


        [Authorize(Roles = "Administrador")]
        // [HttpGet("[action]")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]
        //  public async Task<IEnumerable<AbonoFacturaDto>> consultaFechaAbonos()
        public async Task<IEnumerable<AbonoFacturaDto>> ConsultaFechasAbonos([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {

            var Abonos = await _context.Abonos
                .Include(c => c.Credito.Ventas)
                .Include(c => c.Credito.Abonos)
                .Include(c => c.Venta)
                .Include(c => c.Venta.persona)
                .Where(c => c.Id_Estado == 0)
                .Where(i => i.FechaDePago.Date >= FechaInicio.Date)
                .Where(i => i.FechaDePago.Date <= FechaFin.Date)
                //Kevin
                // .Where(c => c.Venta.estado.Equals("PENDIENTE"))
                //.Where(c  => c.Id_Estado == 0)
                //Kevin
                .Select(c => new AbonoFacturaDto
                {
                    IdAbono = c.Id_Abono,
                    IdCliente = c.Venta.idcliente,
                    IdUsuario = c.Id_Usuario,
                    // MontoAbonado = c.Credito.Abonos.Select(a => a != null).Count() != 0 ? c.Credito.Abonos.Sum(d => d.Monto) : 0,
                    MontoAbonado = c.Credito.Abonos.Where(a => a.Id_Estado == 0).Select(x => x.Monto).Sum(),
                    Fecha = c.FechaDePago,
                    Usuario = c.Usuario.nombre,
                    NombreCliente = c.Venta.persona.nombre,
                    MontoAbono = c.Monto,
                    Codigo = c.CodigoAbono,
                    Pendiente = c.MontoDebido,
                    IdEstado = c.Id_Estado,
                    //  DeudaInicial = c.Credito.Ventas.Sum(v => v.total),
                    // DeudaInicial = c.Venta.Where(x => x.estado == pend).Select(x => x.total).Sum(),
                  //  DeudaInicial = c.Credito.Ventas.Where(x => x.estado.Equals("PENDIENTE")).Select(x => x.total).Sum()
                    DeudaInicial = c.Credito.Ventas.Where(x => x.estado != "Anulado").Select(x => x.total).Sum()

                }).ToListAsync();
            //    Abonos.ForEach(c => c.DeudaPendiente = c.DeudaInicial - c.MontoAbonado);
            Abonos.ForEach(c => c.DeudaPendiente = c.DeudaInicial - c.MontoAbonado > 0 ? c.DeudaInicial - c.MontoAbonado : 0);
            return Abonos.OrderByDescending(c => c.Fecha);

        }

        /*[Authorize(Roles = "Administrador")]*/
        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpGet("[action]/{id}")]
        public async Task<CreditosDto> ObtenerCredito(int Id)
        {
            return await _context.Credito
                .Include(c => c.Abonos)
                .Include(c => c.Estado)
                .Include(c => c.Ventas)
                .Include(c => c.Persona)
                .Where(c => c.Id_Credito == Id)
                .Select(c => new CreditosDto
                {
                    Id_Credito = c.Id_Credito,
                    Id_Persona = c.Id_Persona,
                    NombreDeCliente = c.Persona.nombre,
                    TotalAPagar = c.Ventas.Select(d => d.total).Sum(),
                    Abono = c.Abonos.Sum(d => d.Monto),
                    Pendiente = c.Ventas.Sum(d => d.total) - c.Abonos.Count() != 0 ? c.Abonos.Sum(d => d.Monto) : 0,
                    Abonos = c.Abonos
                         .Select(d => new AbonoDto
                         {
                             Id_Abono = d.Id_Abono,
                             FechaPago = d.FechaDePago,
                             Id_Credito = d.Id_Credito,
                             Monto = d.Monto,
                             Usuario = d.Usuario.nombre
                         }).ToList(),
                    Ventas = c.Ventas
                       .Select(v => new VentasDto
                       {
                           Fecha = v.fecha_hora,
                           Id_Credito = v.IdCredito,
                           Id_Venta = v.idcliente,
                           Total = v.total,
                           Usuario = v.usuario.nombre
                       }).ToList(),
                }).FirstOrDefaultAsync();
        }

        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpPost("[action]")]
        public async Task<IActionResult> Crear([FromBody] CrearAbonoDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
               
                var idVenta = _context.Ventas.Where(c => c.IdCredito == model.Id_Credito && c.tipo_comprobante == "CREDITO" && c.estado == "PENDIENTE").FirstOrDefault().idventa;
                var Credito = _context.Credito.Include(c=> c.Ventas).FirstOrDefault(v => v.Id_Credito == model.Id_Credito);
                var Abonos = _context.Abonos.Count()!=0 ? _context.Abonos.Where(a => a.Id_Credito == model.Id_Credito && a.Id_Estado == 0).Sum(c => c.Monto): 0;

                var total = Abonos + model.Monto;
                var totalventas = Credito.Ventas.Where(x => x.estado == "PENDIENTE").Select(x => x.total).Sum();
             //   if (Credito.Ventas.Sum(c => c.total) >= (Abonos + model.Monto))
                if (totalventas >= total)
                {

                    //var totalventas = Credito.Ventas.Sum(c => c.total);
                    // var totalventas =  Credito.Ventas.Where(x => x.estado == "PENDIENTE").Select(x => x.total).Sum(),

                    // var MontoDebido = Credito.Ventas.Sum(c => c.total) - (Abonos + model.Monto);
                    var MontoDebido = totalventas - total;
                // if ((Abonos + model.Monto) == Credito.Ventas.Sum(c => c.total))
                    if (total == totalventas)
                    {
                        await _context.Ventas.Where(c => c.IdCredito == model.Id_Credito).ForEachAsync(d => d.estado = "CANCELADO");
                        Credito.Id_Estado = 2;
                    }

                    string Codigo = "00-"+ (_context.Abonos.Count()+1).ToString();

                    _context.Abonos.Add(new Abono(id_Credito: model.Id_Credito,
                                           id_Usuario: model.Id_Usuario,
                                           monto: model.Monto,
                                           id_Venta: idVenta,
                                           CodigoAbono: Codigo,
                                           MontoDebido: MontoDebido,
                                           
                                           fechaDePago: DateTime.Now)) ;


                    await _context.SaveChangesAsync();
                    return Ok();
                }

                return BadRequest();
               
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return BadRequest(ex);
            }
        }

        [Authorize(Roles = "Vendedor,Administrador")]
        [HttpPut("[action]/{Id}")]
        public IActionResult RevertirAbono([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var abono = _context.Abonos.Include(a => a.Credito).Include(a => a.Venta).FirstOrDefault(c => c.Id_Abono == id);
                abono.Credito.Id_Estado = 1; 
                abono.Id_Estado = 2;
                abono.Venta.estado = "PENDIENTE";
                _context.SaveChanges();
                _context.Personas.FirstOrDefault(p => p.idpersona == abono.Credito.Id_Persona).Id_Credito = abono.Id_Credito;
                _context.SaveChanges();
                return Ok();

            }
            catch (DbUpdateConcurrencyException ex)
            {
                return BadRequest(ex);
            }
        }


    }
}
