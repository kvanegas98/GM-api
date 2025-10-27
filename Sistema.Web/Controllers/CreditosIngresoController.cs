using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema.Datos;
using Sistema.Entidades.Almacen;
using Sistema.Entidades.Ventas;
using Sistema.Web.Models.Credito;
using Sistema.Web.Models.Ventas.Venta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Sistema.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreditosIngresoController : ControllerBase
    {
        private readonly DbContextSistema _context;

        public CreditosIngresoController(DbContextSistema context)
        {
            _context = context;
        }

        /*[Authorize(Roles = "Administrador")]*/
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<CreditosDto>> Listar()
        {

            try
            {
                int maximoDiasCredito = 65;
                var pend = "PENDIENTE";
                var Creditos = await _context.Credito
               .Include(c => c.AbonosProveedor)
               .Include(c => c.Estado)
               .Include(c => c.Ingresos)
               .Include(c => c.Persona)
               .Where(c => c.Id_Estado == 1)
                .Where(c => c.Ingresos.Select(d => d.estado).Contains(pend))
               //.Where(c => c.Abonos.Select(d => d.Id_Credito == 1))

               // .Where(c => c.Abonos.Select(q => q.Id_Estado == 0

               .Select(c => new CreditosDto
               {
                   Id_Credito = c.Id_Credito,
                   Id_Persona = c.Id_Persona,
                   NombreDeCliente = c.Persona.nombre,
                   TotalAPagar = c.Ingresos.Where(x => x.estado == pend).Select(x => x.total).Sum(),
                   //Dias = (DateTime.Today - (DateTime)c.PrimerCredito.Value.Date).Days.ToString(),
                   Dias = maximoDiasCredito - (DateTime.Today - (DateTime)c.PrimerCredito.Value.Date).Days,
                   //Jefrey
                   // TotalAPagar = c.Ventas.Select(d => d.total).Sum(),
                   // Abono = c.Abonos.Select(a => a != null && c.Id_Estado == 0).Count() != 0 ? c.Abonos.Sum(d => d.Monto) : 0,
                   Abono = c.AbonosProveedor.Where(x => x.Id_Estado == 1).Select(x => x.Monto).Sum(),
                 //  Pendiente = c.y
                   Abonos = c.AbonosProveedor.Where(d => d.Id_Estado == 1)

                   .Select(d => new AbonoDto
                   {
                       Id_Abono = d.Id_Abono,
                       codigoAbono = d.CodigoAbono,
                       FechaPago = d.FechaDePago,
                       Id_Credito = d.Id_Credito,
                       Monto = d.Monto,
                       Usuario = d.Usuario.nombre
                   }).ToList(),
                   Ventas = c.Ingresos.Where(d => d.estado.Equals("PENDIENTE"))
                      .Select(v => new VentasDto
                      {
                          Fecha = v.fecha_hora,
                          Id_Credito = v.IdCredito,
                          Id_Venta = v.idingreso,
                          codigoFactura = v.num_comprobante,
                          //codigoFactura = "",
                          Total = v.total,
                          Usuario = v.usuario.nombre
                      }).ToList()
               })
               .OrderBy(x=> x.Dias)
               .ToListAsync();

                Creditos.ForEach(c =>
                {
                    c.Pendiente = c.TotalAPagar - c.Abono;

                });

                //        var Subject = "";
                //      //  var Contenido = "";
                //        var Subject2 = "";
                //      //  var Contenido2 = "";
                //    List<EmailDTO> Listaemail = new List<EmailDTO>();
                //    List<EmailDTO> Listaemail2 = new List<EmailDTO>();
                //    Creditos.ForEach(c =>
                //    {
                //        c.Pendiente = c.TotalAPagar - c.Abono;
                //        if (c.Dias >=0 && c.Dias<=5)
                //        {
                //            EmailDTO _email = new EmailDTO();
                //            Subject = "RECORDATORIO PAGO";
                //            _email.NombreProveedor = c.NombreDeCliente;
                //            _email.Dias = c.Dias;
                //            _email.Deuda = c.Pendiente;
                //            _email.DeudaInicial = c.TotalAPagar;
                //            _email.TotalAbonado = c.Abono;
                //            _email.CantidadFacturas = c.Ventas.Count();
                //            _email.CantidadAbonos = c.Abonos.Count();
                //            Listaemail.Add(_email);
                //        }
                //        else if (c.Dias < 0)
                //        {
                //             EmailDTO _email2 = new EmailDTO();
                //            _email2.NombreProveedor = c.NombreDeCliente;
                //            _email2.Dias = c.Dias;
                //            _email2.Deuda = c.Pendiente;
                //            _email2.DeudaInicial = c.TotalAPagar;
                //            _email2.TotalAbonado = c.Abono;
                //            _email2.CantidadFacturas = c.Ventas.Count();
                //            _email2.CantidadAbonos = c.Abonos.Count();
                //            Subject2 = "RECORDATORIO PAGO VENCIDO";
                //          //  Contenido2 = "<br/>Dias Atrasados: " + c.Dias + " Proveedor: " + c.NombreDeCliente + " Deuda: $" + c.Pendiente;
                //            Listaemail2.Add(_email2);
                //        }

                //    });
                //    //Pendientes
                //    if(Subject != "")
                ////    if(Subject != "" && Listaemail.Count()>0)
                //    {
                //        string EmailOrigen = "RecordatorioGemaModa@gmail.com";
                //        //string EmailDestino = "RecordatorioGemaModa@gmail.com";
                //        string EmailDestino = "kvanegas98@gmail.com";
                //        string Contrasena = "GemaModa2021";
                //        var heads = new List<String>() { "Nombre Proveedor", "Días restantes", "Deuda-Pendiente","Deuda-Inicial","Total-Abonado", "Cantidad-Facturas","Cantidad-Abonos" };

                // var excelFilePath = ExcelHelper.CreateExcelFromList(Listaemail, heads);

                //        MailMessage oMailMessage = new MailMessage(EmailOrigen, EmailDestino, Subject, "<h4>Sr. Julio Flores, tiene facturas pendientes proximas a vencer. ¡Efectúe el pago al día y garantice no caer en mora.!</h4>");
                //        oMailMessage.IsBodyHtml = true;
                //        oMailMessage.Attachments.Add(new Attachment(excelFilePath));
                //        SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");

                //        smtpClient.EnableSsl = true;
                //        smtpClient.UseDefaultCredentials = false;
                //        smtpClient.Host = "smtp.gmail.com";
                //        smtpClient.Port = 587;
                //        smtpClient.Credentials = new NetworkCredential(EmailOrigen, Contrasena);
                //        smtpClient.Send(oMailMessage);
                //        smtpClient.Dispose();


                //    }
                //    //"<h1>Preciado Sr. Julio Flores, tiene facturas pendientes en mora. ¡Efectúe el pago lo más pronto posible.!</h1>"
                //  //  if (Subject2 != "" && Listaemail2.Count() > 0)
                //  //Mora
                //    if (Subject2 != "")
                //    {

                //        string EmailOrigen = "RecordatorioGemaModa@gmail.com";
                //        //string EmailDestino = "RecordatorioGemaModa@gmail.com";
                //        string EmailDestino = "kvanegas98@gmail.com";
                //        string Contrasena = "GemaModa2021";

                //       // var heads = new List<String>() { "Nombre Proveedor", "Días mora", "Deuda", "Cantidad-Facturas", "Cantidad-Abonos" };
                //        var heads = new List<String>() { "Nombre Proveedor", "Días mora", "Deuda-Pendiente", "Deuda-Inicial", "Total-Abonado", "Cantidad-Facturas", "Cantidad-Abonos" };

                //        var excelFilePath = ExcelHelper.CreateExcelFromList(Listaemail2, heads);

                //        MailMessage oMailMessage = new MailMessage(EmailOrigen, EmailDestino, Subject2,"<h4> Sr.Julio Flores, tiene facturas pendientes en mora. ¡Efectúe el pago lo más pronto posible.! </h4> ");
                //        oMailMessage.Attachments.Add(new Attachment(excelFilePath));
                //        oMailMessage.IsBodyHtml = true;

                //        SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");

                //        smtpClient.EnableSsl = true;
                //        smtpClient.UseDefaultCredentials = false;
                //        smtpClient.Host = "smtp.gmail.com";
                //        smtpClient.Port = 587;
                //        smtpClient.Credentials = new NetworkCredential(EmailOrigen, Contrasena);
                //        smtpClient.Send(oMailMessage);
                //        smtpClient.Dispose();
                //    }


                return Creditos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                throw;
            }

        }


        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<AbonoFacturaDto>> ObtenerAbonos()
        {


            var Abonos = await _context.AbonosProveedor
                .Include(c => c.Credito.Ingresos)
                .Include(c => c.Credito.AbonosProveedor)
                .Include(c => c.Ingreso)
                .Include(c => c.Ingreso.persona)
                //Kevin
                // .Where(c => c.Venta.estado.Equals("PENDIENTE"))
                //.Where(c  => c.Id_Estado == 0)
                //Kevin
                .Select(c => new AbonoFacturaDto
                {
                    IdAbono = c.Id_Abono,
                    IdCliente = c.Ingreso.idproveedor,
                    IdUsuario = c.Id_Usuario,
                    // MontoAbonado = c.Credito.Abonos.Select(a => a != null).Count() != 0 ? c.Credito.Abonos.Sum(d => d.Monto) : 0,
                    MontoAbonado = c.Credito.AbonosProveedor.Where(a => a.Id_Estado == 1).Select(x => x.Monto).Sum(),
                    Fecha = c.FechaDePago,
                    Usuario = c.Usuario.nombre,
                    NombreCliente = c.Ingreso.persona.nombre,
                    MontoAbono = c.Monto,
                    Codigo = c.CodigoAbono,
                    Pendiente = c.MontoDebido,
                    IdEstado = c.Id_Estado,
                    //  DeudaInicial = c.Credito.Ventas.Sum(v => v.total),
                    // DeudaInicial = c.Venta.Where(x => x.estado == pend).Select(x => x.total).Sum(),
                    DeudaInicial = c.Credito.Ingresos.Where(x => x.estado.Equals("PENDIENTE")).Select(x => x.total).Sum()
                }).ToListAsync();
            Abonos.ForEach(c => c.DeudaPendiente = c.DeudaInicial - c.MontoAbonado);
            return Abonos.OrderByDescending(c => c.Fecha);


        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<AbonoFacturaDto>> ObtenerAbonosActivo()
        {


            var Abonos = await _context.AbonosProveedor
                .Include(c => c.Credito.Ingresos)
                .Include(c => c.Credito.AbonosProveedor)
                .Include(c => c.Ingreso)
                .Include(c => c.Ingreso.persona)
                //Kevin
                // .Where(c => c.Venta.estado.Equals("PENDIENTE"))
                .Where(c => c.Id_Estado == 1)
                //Kevin
                .Select(c => new AbonoFacturaDto
                {
                    IdAbono = c.Id_Abono,
                    IdCliente = c.Ingreso.idproveedor,
                    IdUsuario = c.Id_Usuario,
                    // MontoAbonado = c.Credito.Abonos.Select(a => a != null).Count() != 0 ? c.Credito.Abonos.Sum(d => d.Monto) : 0,
                    MontoAbonado = c.Credito.AbonosProveedor.Where(a => a.Id_Estado == 1).Select(x => x.Monto).Sum(),
                    Fecha = c.FechaDePago,
                    Usuario = c.Usuario.nombre,
                    NombreCliente = c.Ingreso.persona.nombre,
                    MontoAbono = c.Monto,
                    Codigo = c.CodigoAbono,
                    Pendiente = c.MontoDebido,
                    IdEstado = c.Id_Estado,
                    //  DeudaInicial = c.Credito.Ventas.Sum(v => v.total),
                    // DeudaInicial = c.Venta.Where(x => x.estado == pend).Select(x => x.total).Sum(),
                    //  DeudaInicial = c.Credito.Ventas.Where(x => x.estado.Equals("PENDIENTE")).Select(x => x.total).Sum()
                    DeudaInicial = c.Credito.Ingresos.Where(x => x.estado != "Anulado").Select(x => x.total).Sum()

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

            var Abonos = await _context.AbonosProveedor
                .Include(c => c.Credito.Ingresos)
                .Include(c => c.Credito.AbonosProveedor)
                .Include(c => c.Ingreso)
                .Include(c => c.Ingreso.persona)
                .Where(c => c.Id_Estado == 1)
                .Where(i => i.FechaDePago.Date >= FechaInicio.Date)
                .Where(i => i.FechaDePago.Date <= FechaFin.Date)
                //Kevin
                // .Where(c => c.Venta.estado.Equals("PENDIENTE"))
                //.Where(c  => c.Id_Estado == 0)
                //Kevin
                .Select(c => new AbonoFacturaDto
                {
                    IdAbono = c.Id_Abono,
                    IdCliente = c.Ingreso.idproveedor,
                    IdUsuario = c.Id_Usuario,
                    // MontoAbonado = c.Credito.Abonos.Select(a => a != null).Count() != 0 ? c.Credito.Abonos.Sum(d => d.Monto) : 0,
                    MontoAbonado = c.Credito.AbonosProveedor.Where(a => a.Id_Estado == 0).Select(x => x.Monto).Sum(),
                    Fecha = c.FechaDePago,
                    Usuario = c.Usuario.nombre,
                    NombreCliente = c.Ingreso.persona.nombre,
                    MontoAbono = c.Monto,
                    Codigo = c.CodigoAbono,
                    Pendiente = c.MontoDebido,
                    IdEstado = c.Id_Estado,
                    //  DeudaInicial = c.Credito.Ventas.Sum(v => v.total),
                    // DeudaInicial = c.Venta.Where(x => x.estado == pend).Select(x => x.total).Sum(),
                    //  DeudaInicial = c.Credito.Ventas.Where(x => x.estado.Equals("PENDIENTE")).Select(x => x.total).Sum()
                    DeudaInicial = c.Credito.Ingresos.Where(x => x.estado != "Anulado").Select(x => x.total).Sum()

                }).ToListAsync();
            //    Abonos.ForEach(c => c.DeudaPendiente = c.DeudaInicial - c.MontoAbonado);
            Abonos.ForEach(c => c.DeudaPendiente = c.DeudaInicial - c.MontoAbonado > 0 ? c.DeudaInicial - c.MontoAbonado : 0);
            return Abonos.OrderByDescending(c => c.Fecha);

        }

        /*[Authorize(Roles = "Administrador")]*/
        [Authorize(Roles = "Almacenero,Administrador")]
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

        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPost("[action]")]
        public async Task<IActionResult> Crear([FromBody] CrearAbonoDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {

                var idIngreso = _context.Ingresos.Where(c => c.IdCredito == model.Id_Credito && c.tipo_comprobante == "CREDITO" && c.estado == "PENDIENTE").FirstOrDefault().idingreso;
                var Credito = _context.Credito.Include(c => c.Ingresos).FirstOrDefault(v => v.Id_Credito == model.Id_Credito);
                var Abonos = _context.AbonosProveedor.Count() != 0 ? _context.AbonosProveedor.Where(a => a.Id_Credito == model.Id_Credito && a.Id_Estado == 1).Sum(c => c.Monto) : 0;

                var total = Abonos + model.Monto;
                var totalventas = Credito.Ingresos.Where(x => x.estado == "PENDIENTE").Select(x => x.total).Sum();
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
                        await _context.Ingresos.Where(c => c.IdCredito == model.Id_Credito).ForEachAsync(d => d.estado = "CANCELADO");
                        Credito.Id_Estado = 2;
                    }

                    string Codigo = "00-" + (_context.AbonosProveedor.Count() + 1).ToString();

                    _context.AbonosProveedor.Add(new AbonoProveedor(id_Credito: model.Id_Credito,
                                           id_Usuario: model.Id_Usuario,
                                           monto: model.Monto,
                                           id_Ingreso: idIngreso,
                                           CodigoAbono: Codigo,
                                           MontoDebido: MontoDebido,
                                           idEstado: 1,
                                           fechaDePago: DateTime.Now)); 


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

        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPut("[action]/{Id}")]
        public IActionResult RevertirAbono([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var abono = _context.AbonosProveedor.Include(a => a.Credito).Include(a => a.Ingreso).FirstOrDefault(c => c.Id_Abono == id);
                abono.Credito.Id_Estado = 1;
                abono.Id_Estado = 2;
                abono.Ingreso.estado = "PENDIENTE";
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
