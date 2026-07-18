using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Zona;

namespace Sistema.Datos.Mapping.Zona
{
    public class ZonaTrasladoEmpresaDetalleMap : IEntityTypeConfiguration<ZonaTrasladoEmpresaDetalle>
    {
        public void Configure(EntityTypeBuilder<ZonaTrasladoEmpresaDetalle> builder)
        {
            builder.ToTable("traslado_empresa_detalle")
                .HasKey(d => d.id);
            builder.Property(d => d.nombre_producto)
                .HasMaxLength(400);
            builder.Property(d => d.precio)
                .HasColumnType("decimal(18,2)");
            builder.Property(d => d.estado_linea)
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("Pendiente");
        }
    }
}
