using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sistema.Entidades.Zona;

namespace Sistema.Datos.Mapping.Zona
{
    public class ZonaProductoMap : IEntityTypeConfiguration<ZonaProducto>
    {
        public void Configure(EntityTypeBuilder<ZonaProducto> builder)
        {
            builder.ToTable("Productos")
                .HasKey(p => p.Id);
            builder.Property(p => p.Nombre)
                .HasMaxLength(400)
                .IsRequired();
            builder.Property(p => p.Descripcion)
                .HasMaxLength(2000);
            builder.Property(p => p.Precio)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            builder.Property(p => p.ImageUrl)
                .HasMaxLength(4096);
            builder.Property(p => p.SKU)
                .HasMaxLength(50);
            builder.Property(p => p.CreatedAt)
                .ValueGeneratedOnAdd(); // Default fn_GetNicaraguaTime() en BD; nunca asignar desde codigo
            builder.Property(p => p.Stock)
                .HasDefaultValue(0);
            builder.Property(p => p.PrecioCompra)
                .HasColumnType("decimal(18,2)")
                .HasColumnName("PrecioCompra");
            builder.HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId);
        }
    }
}
