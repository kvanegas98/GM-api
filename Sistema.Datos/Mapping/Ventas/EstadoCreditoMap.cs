using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Ventas.Credito;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Ventas
{
    public class EstadoCreditoMap : IEntityTypeConfiguration<EstadoCredito>
    {
        public void Configure(EntityTypeBuilder<EstadoCredito> builder)
        {
            builder.ToTable("Estado_Credito")
                 .HasKey(d => d.Id_Estado);
        }
    }
}
