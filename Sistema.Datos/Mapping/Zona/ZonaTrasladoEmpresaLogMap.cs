using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Zona;

namespace Sistema.Datos.Mapping.Zona
{
    public class ZonaTrasladoEmpresaLogMap : IEntityTypeConfiguration<ZonaTrasladoEmpresaLog>
    {
        public void Configure(EntityTypeBuilder<ZonaTrasladoEmpresaLog> builder)
        {
            builder.ToTable("traslado_empresa_log")
                .HasKey(t => t.id);
            builder.Property(t => t.evento)
                .HasMaxLength(100)
                .IsRequired();
        }
    }
}
