using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Gastos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Gastos
{
    public class CategoriagMap : IEntityTypeConfiguration<Categoriag>
    {
        public void Configure(EntityTypeBuilder<Categoriag> builder)
        {
            builder.ToTable("categoriag")
                .HasKey(c => c.idcategoriagastos);
            builder.Property(c => c.nombre)
                .HasMaxLength(50);
            builder.Property(c => c.descripcion)
                .HasMaxLength(256);
        }
    }
}
