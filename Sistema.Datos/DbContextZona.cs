using Microsoft.EntityFrameworkCore;
using Sistema.Datos.Mapping.Zona;
using Sistema.Entidades.Zona;

namespace Sistema.Datos
{
    public class DbContextZona : DbContext
    {
        public DbSet<ZonaProducto> Productos { get; set; }
        public DbSet<ZonaCategoria> Categorias { get; set; }
        public DbSet<ZonaTrasladoEmpresa> TrasladosEmpresa { get; set; }
        public DbSet<ZonaTrasladoEmpresaDetalle> TrasladoEmpresaDetalles { get; set; }
        public DbSet<ZonaTrasladoEmpresaExcepcion> TrasladoEmpresaExcepciones { get; set; }
        public DbSet<ZonaTrasladoEmpresaLog> TrasladoEmpresaLogs { get; set; }

        public DbContextZona(DbContextOptions<DbContextZona> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ZonaProductoMap());
            modelBuilder.ApplyConfiguration(new ZonaCategoriaMap());
            modelBuilder.ApplyConfiguration(new ZonaTrasladoEmpresaMap());
            modelBuilder.ApplyConfiguration(new ZonaTrasladoEmpresaDetalleMap());
            modelBuilder.ApplyConfiguration(new ZonaTrasladoEmpresaExcepcionMap());
            modelBuilder.ApplyConfiguration(new ZonaTrasladoEmpresaLogMap());
        }
    }
}
