using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Almacen;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Almacen
{
    public class DetalleTrasladoMap : IEntityTypeConfiguration<DetalleTraslado>
    {
        public void Configure(EntityTypeBuilder<DetalleTraslado> builder)
        {
            builder.ToTable("DetalleTraslado")
               .HasKey(d => d.Id);

        }
    }
}
