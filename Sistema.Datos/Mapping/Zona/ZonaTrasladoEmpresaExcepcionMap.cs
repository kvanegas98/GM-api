using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Zona;

namespace Sistema.Datos.Mapping.Zona
{
    public class ZonaTrasladoEmpresaExcepcionMap : IEntityTypeConfiguration<ZonaTrasladoEmpresaExcepcion>
    {
        public void Configure(EntityTypeBuilder<ZonaTrasladoEmpresaExcepcion> builder)
        {
            builder.ToTable("traslado_empresa_excepcion")
                .HasKey(t => t.id);
            builder.Property(t => t.nombre_producto)
                .HasMaxLength(400);
            builder.Property(t => t.motivo)
                .HasMaxLength(500)
                .IsRequired();
            builder.Property(t => t.estado)
                .HasMaxLength(20)
                .HasDefaultValue("pendiente");
        }
    }
}
