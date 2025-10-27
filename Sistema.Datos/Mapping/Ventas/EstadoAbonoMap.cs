using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Ventas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Ventas
{
    public class EstadoAbonoMap : IEntityTypeConfiguration<EstadoAbono>
    {
        public void Configure(EntityTypeBuilder<EstadoAbono> builder)
        {
            builder.ToTable("Estado_Abono")
                   .HasKey(d => d.Id_Estado);

        }
    }
}
