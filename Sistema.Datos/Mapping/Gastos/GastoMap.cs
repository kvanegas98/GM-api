using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Gastos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Datos.Mapping.Gastos
{
    public class GastoMap : IEntityTypeConfiguration<Gasto>
    {
        public void Configure(EntityTypeBuilder<Gasto> builder)
        {
            builder.ToTable("gastos")
                .HasKey(a => a.idgastos);
        }
    }
}
