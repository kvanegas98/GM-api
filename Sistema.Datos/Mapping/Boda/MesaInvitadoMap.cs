using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Boda;

namespace Sistema.Datos.Mapping.Boda
{
    public class MesaInvitadoMap : IEntityTypeConfiguration<MesaInvitado>
    {
        public void Configure(EntityTypeBuilder<MesaInvitado> builder)
        {
            builder.ToTable("MesaInvitado")
                .HasKey(a => a.MesaInvitadoId);
        }
    }
}
