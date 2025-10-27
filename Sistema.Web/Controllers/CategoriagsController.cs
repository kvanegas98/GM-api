using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    public class CategoriagsController : ControllerBase
    {
        private readonly DbContextSistema _context;

        public CategoriagsController(DbContextSistema context)
        {
            _context = context;
        }

        // GET: api/Categoriags/Listar
        [HttpGet("[action]")]
        public async Task<IEnumerable<CategoriagViewModel>> Listar()
        {
            var cat = await _context.Categoriags.ToListAsync();

            return cat.Select(c => new CategoriagViewModel
            {
                idcategoriagastos = c.idcategoriagastos,
                nombre = c.nombre,
                descripcion = c.descripcion,
                condicion = c.condicion
            });

        }

        private bool CategoriagExists(int id)
        {
            return _context.Categoriags.Any(e => e.idcategoriagastos == id);
        }
    }
}