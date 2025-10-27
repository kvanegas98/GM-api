using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Ventas.Credito;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Ventas
{
    public class CreditoMap : IEntityTypeConfiguration<Credito>
    {
        public void Configure(EntityTypeBuilder<Credito> builder)
        {
            builder.ToTable("Credito")
                 .HasKey(d => d.Id_Credito);

            builder.HasOne(c => c.Estado)
                .WithMany(c => c.Creditos);

            builder.HasOne(c => c.Persona)
                .WithOne(c => c.Credito);
                

        }
    }
}
