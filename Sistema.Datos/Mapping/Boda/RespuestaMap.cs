using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Boda;

namespace Sistema.Datos.Mapping.Boda
{
    public class RespuestaMap : IEntityTypeConfiguration<Respuesta>
    {
        public void Configure(EntityTypeBuilder<Respuesta> builder)
        {
            builder.ToTable("Respuesta")
                .HasKey(a => a.IdRespuesta);
        }
    }
}
