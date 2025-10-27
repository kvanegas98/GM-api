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
using Sistema.Entidades.Boda;
using Sistema.Web.Models.Almacen.Articulo;
using Sistema.Web.Models.Almacen.Traslado;
using Sistema.Web.Models.Boda;
using Sistema.Web.Models.Error;
using System.Dynamic;

namespace Sistema.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BodaController : ControllerBase
    {
        private readonly DbContextSistema _context;

        public BodaController(DbContextSistema context)
        {
            _context = context;
        }

        [HttpGet("[action]/{codigo}")]
        public object getWeddingByCode([FromRoute] string codigo)
        {
           codigo = codigo.ToUpper();
            var result = _context.Grupos
                 .Where(g => g.Codigo == codigo)
                 .Select(g => new
                 {
                     IdGrupo = g.IdGrupo,
                     Nombre = g.Nombre,
                     Codigo = g.Codigo,
                     AdultosInvitados = g.invitados.Count(),
                     Confirmado = g.invitados.Any(i => i.respuestas.Any(r => r.Confirmado)),
                     AdultosConfirmados = g.invitados.SelectMany(i => i.respuestas)
                                                      .Count(r => r.ConfirmacionAsistencia == "yes"),
                     AdultosCancelados = g.invitados.SelectMany(i => i.respuestas)
                                                     .Count(r => r.ConfirmacionAsistencia == "no"),
                     InvitadosRegistrados = g.invitados.SelectMany(i => i.respuestas)
                                                     .Count(r => r.Confirmado == true),
                     InvitadosVista = g.invitados.Select(i => new
                     {
                         i.IdInvitado,
                         i.IdGrupo,
                         Confirmado = i.respuestas.Any(r => r.Confirmado),
                         NombreInvitado = i.Nombre,
                         ConfirmacionAsistencia = i.respuestas.Select(x=> x.ConfirmacionAsistencia)
                     }).ToList()
                 })
                 .FirstOrDefault();

            if(result == null)
            {
                 return NotFound(new { message = $"El código '{codigo}' no existe, favor digite un código correcto" });
            }

            else
            {
                return result;
            }

        }

        [HttpGet("[action]/{codigo}")]
        public object getguests([FromRoute] string codigo)
        {
            codigo = codigo.ToUpper();
            var result = _context.Grupos
                    .Where(g => codigo == "0" ||
                    (codigo == "1" && g.FamiliaOrigen == "Novio") ||
                    (codigo == "2" && g.FamiliaOrigen == "Novia")) 
                 .Select(g => new
                 {
                     IdGrupo = g.IdGrupo,
                     Nombre = g.Nombre,
                     Codigo = g.Codigo,
                     Familia = g.FamiliaOrigen,
                     telefono = g.telefono,
                     AdultosInvitados = g.invitados.Count(),
                     Confirmado = g.invitados.Any(i => i.respuestas.Any(r => r.Confirmado)),
                     Mensaje = g.invitados.SelectMany(i => i.respuestas)
                     .Select(r => r.Mensaje)
                     .FirstOrDefault(m => !string.IsNullOrEmpty(m)),
                     Confirmados = g.invitados.SelectMany(i => i.respuestas)
                                                      .Count(r => r.ConfirmacionAsistencia == "yes"),
                     Cancelados = g.invitados.SelectMany(i => i.respuestas)
                                                     .Count(r => r.ConfirmacionAsistencia == "no"),
                     Registrados = g.invitados.SelectMany(i => i.respuestas)
                                                     .Count(r => r.Confirmado == true),
                     InvitadosVista = g.invitados
                          .Select(i => new
                          {
                              i.IdInvitado,
                              i.IdGrupo,
                              Confirmado = i.respuestas.Any(r => r.Confirmado),
                              NombreInvitado = i.Nombre,
                              ConfirmacionAsistencia = i.respuestas
                                        .Select(x => x.ConfirmacionAsistencia)
                                        .FirstOrDefault()
                          }).ToList()
                 })
    .ToList();


            return result;


        }

        [HttpGet("[action]/{idGrupo}")]
        public object GetTableByCode([FromRoute] int idGrupo)
        {
            var result = (from m in _context.Mesas
                                     join mi in _context.MesaInvitados on m.MesaId equals mi.MesaId
                                     join i in _context.Invitados on mi.IdInvitado equals i.IdInvitado
                                     join g in _context.Grupos  on i.IdGrupo equals g.IdGrupo
                                     where g.IdGrupo == idGrupo
                                     group new { m, i } by new { m.MesaId, m.Nombre,m.FamiliaOrigen } into g
                                     select new
                                     {
                                         mesa = g.Key.Nombre,
                                         familia = g.Key.FamiliaOrigen,
                                         invitados = g.Select(x => new
                                         {
                                             nombreInvitado = x.i.Nombre
                                         }).ToList()
                                     }).ToList();

            return result;

        }

        [HttpGet("[action]")]
        public object GetTables()
        {
            var result = (from m in _context.Mesas
                          join mi in _context.MesaInvitados on m.MesaId equals mi.MesaId
                          join i in _context.Invitados on mi.IdInvitado equals i.IdInvitado
                          group new { m, i } by new { m.MesaId, m.Nombre, m.FamiliaOrigen } into g
                          select new
                          {
                              mesa = g.Key.Nombre,
                              familia = g.Key.FamiliaOrigen,
                              invitados = g.Select(x => new
                              {
                                  nombreInvitado = x.i.Nombre
                              }).ToList()
                          }).ToList();


            return result;


        }
        [HttpPost("[action]/{codigo}")]
        public IActionResult GetGuestsdynamic([FromRoute] string codigo, [FromBody] GuestRequest request)
        {
            codigo = codigo.ToUpper();
            var query = _context.Grupos
                .Where(g => codigo == "0" ||
                            (codigo == "1" && g.FamiliaOrigen == "Novio") ||
                            (codigo == "2" && g.FamiliaOrigen == "Novia"));

            var result = query.ToList().Select(g => MapToDynamic(g, request.Fields)).ToList();

            return Ok(result);
        }

        private dynamic MapToDynamic(Grupo grupo, List<string> fields)
        {
            dynamic expando = new ExpandoObject();
            var expandoDict = (IDictionary<string, object>)expando;

            if (fields.Contains("IdGrupo")) expandoDict["IdGrupo"] = grupo.IdGrupo;
            if (fields.Contains("Nombre")) expandoDict["Nombre"] = grupo.Nombre;
            if (fields.Contains("Codigo")) expandoDict["Codigo"] = grupo.Codigo;
            if (fields.Contains("Familia")) expandoDict["Familia"] = grupo.FamiliaOrigen;
            if (fields.Contains("Telefono")) expandoDict["Telefono"] = grupo.telefono;
            if (fields.Contains("AdultosInvitados")) expandoDict["AdultosInvitados"] = grupo.invitados?.Count() ?? 0;
            if (fields.Contains("Confirmado")) expandoDict["Confirmado"] = grupo.invitados?.Any(i => i.respuestas?.Any(r => r.Confirmado) ?? false) ?? false;
            if (fields.Contains("Confirmados")) expandoDict["Confirmados"] = grupo.invitados?.SelectMany(i => i.respuestas ?? Enumerable.Empty<Respuesta>()).Count(r => r.ConfirmacionAsistencia == "yes") ?? 0;
            if (fields.Contains("Cancelados")) expandoDict["Cancelados"] = grupo.invitados?.SelectMany(i => i.respuestas ?? Enumerable.Empty<Respuesta>()).Count(r => r.ConfirmacionAsistencia == "no") ?? 0;
            if (fields.Contains("Registrados")) expandoDict["Registrados"] = grupo.invitados?.SelectMany(i => i.respuestas ?? Enumerable.Empty<Respuesta>()).Count(r => r.Confirmado == true) ?? 0;

            if (fields.Contains("InvitadosVista"))
            {
                var invitadosVista = grupo.invitados?.Select(i => MapInvitadoToDynamic(i)).ToList();
                expandoDict["InvitadosVista"] = invitadosVista;
            }

            return expando;
        }

        private dynamic MapInvitadoToDynamic(Invitado invitado)
        {
            dynamic expando = new ExpandoObject();
            var expandoDict = (IDictionary<string, object>)expando;

            expandoDict["IdInvitado"] = invitado.IdInvitado;
            expandoDict["IdGrupo"] = invitado.IdGrupo;
            expandoDict["Confirmado"] = invitado.respuestas?.Any(r => r.Confirmado) ?? false;
            expandoDict["NombreInvitado"] = invitado.Nombre;
            expandoDict["ConfirmacionAsistencia"] = invitado.respuestas?.Select(x => x.ConfirmacionAsistencia).FirstOrDefault();

            return expando;
        }
    


    // POST: api/Articulos/Crear
    //   [Authorize(Roles = "Vendedor,Administrador")]
    [HttpPost("[action]")]
        public async Task<IActionResult> Crear([FromBody] List<RespuestaViewModel> model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
          
          
            try
            {
                model.ForEach(c =>
                {
                    _context.Respuestas.Add(new Respuesta
                    {
                        IdInvitado = c.IdInvitado,
                        IdGrupo = c.IdGrupo,
                        Confirmado = true,
                        ConfirmacionAsistencia = c.ConfirmacionAsistencia,
                        Mensaje = c.Mensaje
                    });
                });
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest();
            }

            return Ok();
        }

       
    }
}