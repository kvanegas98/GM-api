using Microsoft.EntityFrameworkCore;
using Sistema.Datos.Mapping.Almacen;
using Sistema.Datos.Mapping.Boda;
using Sistema.Datos.Mapping.Gastos;
using Sistema.Datos.Mapping.Mobile;
using Sistema.Datos.Mapping.Usuarios;
using Sistema.Datos.Mapping.Ventas;
using Sistema.Entidades.Almacen;
using Sistema.Entidades.Boda;
using Sistema.Entidades.Gastos;
using Sistema.Entidades.Mobile;
using Sistema.Entidades.Usuarios;
using Sistema.Entidades.Ventas;
using Sistema.Entidades.Ventas.Credito;


namespace Sistema.Datos
{
    public class DbContextSistema : DbContext
    {
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Ingreso> Ingresos { get; set; }
        public DbSet<DetalleIngreso> DetallesIngresos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVentas { get; set; }
        public DbSet<Categoriag> Categoriags { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Credito> Credito { get; set; }
        public DbSet<EstadoCredito> EstadoCreditos { get; set; }
        public DbSet<Abono> Abonos { get; set; }
        public DbSet<AbonoProveedor> AbonosProveedor { get; set; }
        public DbSet<EstadoAbono> EstadoAbono { get; set; }
        public DbSet<Sucursal> Sucursal { get; set; }
        public DbSet<SucursalArticulo> SucursalArituclo { get; set; }
        public DbSet<Traslado> Traslado { get; set; }
        public DbSet<DetalleTraslado> DetalleTraslados { get; set; }
        public DbSet<ConfiguracionPrecioMobile> ConfiguracionPrecioMobile { get; set; }
        public DbSet<Grupo> Grupos { get; set; }
        public DbSet<Invitado> Invitados { get; set; }
        public DbSet<Respuesta> Respuestas { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<MesaInvitado> MesaInvitados { get; set; }
        public DbSet<TrasladoEmpresa> TrasladosEmpresa { get; set; }
        public DbSet<TrasladoEmpresaDetalle> TrasladoEmpresaDetalles { get; set; }
        public DbSet<TrasladoEmpresaExcepcion> TrasladoEmpresaExcepciones { get; set; }
        public DbSet<TrasladoEmpresaLog> TrasladoEmpresaLogs { get; set; }


        public DbContextSistema(DbContextOptions<DbContextSistema> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new CategoriaMap());
            modelBuilder.ApplyConfiguration(new ArticuloMap());
            modelBuilder.ApplyConfiguration(new RolMap());
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new PersonaMap());
            modelBuilder.ApplyConfiguration(new IngresoMap());
            modelBuilder.ApplyConfiguration(new DetalleIngresoMap());
            modelBuilder.ApplyConfiguration(new VentaMap());
            modelBuilder.ApplyConfiguration(new DetalleVentaMap());
            modelBuilder.ApplyConfiguration(new CategoriagMap());
            modelBuilder.ApplyConfiguration(new GastoMap());
            modelBuilder.ApplyConfiguration(new CreditoMap());
            modelBuilder.ApplyConfiguration(new EstadoCreditoMap());
            modelBuilder.ApplyConfiguration(new AbonoMap());
            modelBuilder.ApplyConfiguration(new AbonoProveedorMap());
            modelBuilder.ApplyConfiguration(new EstadoAbonoMap());
            modelBuilder.ApplyConfiguration(new SucursalMap());
            modelBuilder.ApplyConfiguration(new SucursalArticuloMap());
            modelBuilder.ApplyConfiguration(new TrasladoMap());
            modelBuilder.ApplyConfiguration(new DetalleTrasladoMap());
            modelBuilder.ApplyConfiguration(new ConfiguracionPrecioMobileMap());
            modelBuilder.ApplyConfiguration(new GrupoMap());
            modelBuilder.ApplyConfiguration(new InvitadoMap());
            modelBuilder.ApplyConfiguration(new RespuestaMap());
            modelBuilder.ApplyConfiguration(new MesaMap());
            modelBuilder.ApplyConfiguration(new MesaInvitadoMap());
            modelBuilder.ApplyConfiguration(new TrasladoEmpresaMap());
            modelBuilder.ApplyConfiguration(new TrasladoEmpresaDetalleMap());
            modelBuilder.ApplyConfiguration(new TrasladoEmpresaExcepcionMap());
            modelBuilder.ApplyConfiguration(new TrasladoEmpresaLogMap());

        }

    }
}
