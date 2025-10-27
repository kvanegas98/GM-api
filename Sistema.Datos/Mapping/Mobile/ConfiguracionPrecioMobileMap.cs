using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Mobile;

namespace Sistema.Datos.Mapping.Mobile
{
    public class ConfiguracionPrecioMobileMap : IEntityTypeConfiguration<ConfiguracionPrecioMobile>
    {
        public void Configure(EntityTypeBuilder<ConfiguracionPrecioMobile> builder)
        {
            builder.ToTable("ConfiguracionPrecioMobile")
               .HasKey(p => p.IdConfiguracionPrecioMobile);
        }
    }
}
