using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Zona;

namespace Sistema.Datos.Mapping.Zona
{
    public class ZonaCategoriaMap : IEntityTypeConfiguration<ZonaCategoria>
    {
        public void Configure(EntityTypeBuilder<ZonaCategoria> builder)
        {
            builder.ToTable("Categorias")
                .HasKey(c => c.Id);
            builder.Property(c => c.Nombre)
                .HasMaxLength(200)
                .IsRequired();
        }
    }
}
