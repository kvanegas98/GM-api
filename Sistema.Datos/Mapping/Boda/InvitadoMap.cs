using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Boda;
namespace Sistema.Datos.Mapping.Boda
{
    public class InvitadoMap : IEntityTypeConfiguration<Invitado>
    {
        public void Configure(EntityTypeBuilder<Invitado> builder)
        {
            builder.ToTable("Invitado")
                .HasKey(a => a.IdInvitado);
        }
    }
}
