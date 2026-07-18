using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Almacen;

namespace Sistema.Datos.Mapping.Almacen
{
    public class TrasladoEmpresaLogMap : IEntityTypeConfiguration<TrasladoEmpresaLog>
    {
        public void Configure(EntityTypeBuilder<TrasladoEmpresaLog> builder)
        {
            builder.ToTable("traslado_empresa_log")
                .HasKey(t => t.id);
            builder.Property(t => t.evento)
                .HasMaxLength(100)
                .IsRequired();
        }
    }
}
