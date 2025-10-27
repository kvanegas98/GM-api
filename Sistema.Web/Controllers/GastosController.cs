using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema.Datos;
using Sistema.Entidades.Gastos;
using Sistema.Web.Models.Gastos;

namespace Sistema.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GastosController : ControllerBase
    {
        private readonly DbContextSistema _context;

        public GastosController(DbContextSistema context)
        {
            _context = context;
        }

        // GET: api/Gastos
        [HttpGet]
        public IEnumerable<Gasto> GetGastos()
        {
            return _context.Gastos;
        }

        // GET: api/Gastos/Listar
        [Authorize(Roles = "Administrador")]
        [HttpGet("[action]")]
        public async Task<IEnumerable<GastoViewModel>> Listar()
        {
            var gasto = await _context.Gastos.Include(g => g.categoria).OrderByDescending(x=> x.fecha_hora).ToListAsync();

            return gasto.Select(g => new GastoViewModel
            {
                idgastos = g.idgastos,
                idcategoria = g.idcategoriagastos,
                categoria = g.categoria.nombre,
                nombre = g.nombre,
                fecha_hora = g.fecha_hora,
                valor = g.valor,
                descripcion = g.descripcion,

            });

        }
        // POST: api/Articulos/Crear
        [Authorize(Roles = "Administrador")]
        [HttpPost("[action]")]
        public async Task<IActionResult> Crear([FromBody] CrearViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var fechaHora = DateTime.Now;

            Gasto gasto = new Gasto
            {
                idcategoriagastos = model.idcategoriagastos,
                nombre = model.nombre,
                fecha_hora = fechaHora,
                valor = model.valor,
                descripcion = model.descripcion,

            };

            _context.Gastos.Add(gasto);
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
        // PUT: api/Gastos/Actualizar
        [Authorize(Roles = "Almacenero,Administrador")]
        [HttpPut("[action]")]
        public async Task<IActionResult> Actualizar([FromBody] ActualizarViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (model.idgastos <= 0)
            {
                return BadRequest();
            }

            var gasto = await _context.Gastos.FirstOrDefaultAsync(g => g.idgastos == model.idgastos);

            if (gasto == null)
            {
                return NotFound();
            }
            var fechaHora = DateTime.Now;

            gasto.idcategoriagastos = model.idcategoriagastos;
            gasto.nombre = model.nombre;
            gasto.fecha_hora = fechaHora;
            gasto.valor = model.valor;
            gasto.descripcion = model.descripcion;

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
        // GET: api/Gastos/ConsultaFechas/FechaInicio/FechaFin
        [Authorize(Roles = "Administrador")]
        [HttpGet("[action]/{FechaInicio}/{FechaFin}")]
        public async Task<IEnumerable<GastoViewModel>> ConsultaFechas([FromRoute] DateTime FechaInicio, DateTime FechaFin)
        {
            var gasto = await _context.Gastos
                .Include(g => g.categoria)
                .Where(g => g.fecha_hora.Date >= FechaInicio.Date)
                .Where(i => i.fecha_hora.Date <= FechaFin.Date)
                .OrderByDescending(g => g.idgastos)
                .Take(100)
                .ToListAsync();

            return gasto.Select(g => new GastoViewModel
            {
                idgastos = g.idgastos,
                idcategoria = g.idcategoriagastos,
                nombre = g.nombre,
                valor = g.valor,
                descripcion = g.descripcion,

                /*idgastos = g.idgastos,
                idcategoria = g.idcategoriagastos,
                categoria = g.categoria.nombre,
                nombre = g.nombre,
                fecha_hora = g.fecha_hora,
                valor = g.valor,
                descripcion = g.descripcion,*/

            }); ;

        }

        private bool GastoExists(int id)
        {
            return _context.Gastos.Any(e => e.idgastos == id);
        }
    }
}