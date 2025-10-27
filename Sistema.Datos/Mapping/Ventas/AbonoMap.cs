using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Ventas;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Ventas
{
    public class AbonoMap : IEntityTypeConfiguration<Abono>
    {
        public void Configure(EntityTypeBuilder<Abono> builder)
        {
            builder.ToTable("Abono")
               .HasKey(p => p.Id_Abono);
            builder.Property(a => a.CodigoAbono)
                .HasMaxLength(10);

            builder.HasIndex(c => c.CodigoAbono)
                .IsUnique();

            builder.HasOne(c => c.Credito)
                 .WithMany(c => c.Abonos)
                 .HasForeignKey(c => c.Id_Credito);

            builder.HasOne(c => c.Usuario)
                .WithMany(c => c.Abonos)
                .HasForeignKey(c => c.Id_Usuario);

            builder.HasOne(c => c.Venta)
                .WithMany(c => c.Abonos)
                .HasForeignKey(c => c.Id_Venta);

               
        }
    }
}
