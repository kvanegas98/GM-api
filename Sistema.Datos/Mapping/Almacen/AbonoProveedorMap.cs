using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Almacen;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Ventas
{
    public class AbonoProveedorMap : IEntityTypeConfiguration<AbonoProveedor>
    {
        public void Configure(EntityTypeBuilder<AbonoProveedor> builder)
        {
            builder.ToTable("AbonoProveedor")
               .HasKey(p => p.Id_Abono);
            builder.Property(a => a.CodigoAbono)
                .HasMaxLength(10);

            builder.HasIndex(c => c.CodigoAbono)
                .IsUnique();

            builder.HasOne(c => c.Credito)
                 .WithMany(c => c.AbonosProveedor)
                 .HasForeignKey(c => c.Id_Credito);

            builder.HasOne(c => c.Usuario)
                .WithMany(c => c.AbonosPoveedor)
                .HasForeignKey(c => c.Id_Usuario);

            builder.HasOne(c => c.Ingreso)
                .WithMany(c => c.AbonosProveedor)
                .HasForeignKey(c => c.Id_Ingreso);

               
        }
    }
}
