using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Almacen;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Almacen
{
    public class SucursalArticuloMap : IEntityTypeConfiguration<SucursalArticulo>
    {
        public void Configure(EntityTypeBuilder<SucursalArticulo> builder)
        {
            builder.ToTable("sucursalArticulo")
               .HasKey(d => d.Id);

        }
    }
   

}
