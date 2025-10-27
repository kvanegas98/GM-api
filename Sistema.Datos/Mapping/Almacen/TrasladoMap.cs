using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Almacen;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Almacen
{
    class TrasladoMap : IEntityTypeConfiguration<Traslado>
    {
        public void Configure(EntityTypeBuilder<Traslado> builder)
        {
            builder.ToTable("Traslado")
               .HasKey(d => d.IdTraslado);
            


        }
    }
}
