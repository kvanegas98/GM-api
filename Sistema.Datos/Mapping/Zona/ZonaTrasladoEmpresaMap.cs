using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Zona;

namespace Sistema.Datos.Mapping.Zona
{
    public class ZonaTrasladoEmpresaMap : IEntityTypeConfiguration<ZonaTrasladoEmpresa>
    {
        public void Configure(EntityTypeBuilder<ZonaTrasladoEmpresa> builder)
        {
            builder.ToTable("traslado_empresa")
                .HasKey(t => t.transfer_id);
            builder.Property(t => t.numero_traslado)
                .HasMaxLength(20);
            builder.Property(t => t.rol)
                .HasMaxLength(10)
                .IsRequired();
            builder.Property(t => t.sistema_contraparte)
                .HasMaxLength(10)
                .HasDefaultValue("GEMA");
            builder.Property(t => t.sucursal_origen_nombre)
                .HasMaxLength(100);
            builder.Property(t => t.descripcion)
                .HasMaxLength(256);
            builder.Property(t => t.estado)
                .HasMaxLength(20)
                .IsRequired();
            builder.Property(t => t.intentos)
                .HasDefaultValue(0);
            builder.Property(t => t.nombre_usuario)
                .HasMaxLength(150);
            builder.Property(t => t.cancelado_por)
                .HasMaxLength(150);
        }
    }
}
