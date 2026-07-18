using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Almacen;

namespace Sistema.Datos.Mapping.Almacen
{
    public class TrasladoEmpresaDetalleMap : IEntityTypeConfiguration<TrasladoEmpresaDetalle>
    {
        public void Configure(EntityTypeBuilder<TrasladoEmpresaDetalle> builder)
        {
            builder.ToTable("traslado_empresa_detalle")
                .HasKey(d => d.id);
            builder.Property(d => d.nombre_producto)
                .HasMaxLength(400);
            builder.Property(d => d.precio_venta)
                .HasColumnType("decimal(11,2)");
            builder.Property(d => d.estado_linea)
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("Pendiente");
        }
    }
}
