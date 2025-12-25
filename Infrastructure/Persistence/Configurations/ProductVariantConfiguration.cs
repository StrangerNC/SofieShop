using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.OldPrice).HasPrecision(18, 2);
        builder.HasIndex(p => p.Sku).IsUnique();
        builder.Property(p => p.Attributes)
            .HasColumnType("jsonb");
        builder.Property(p => p.ImageUrls)
            .HasColumnType("jsonb");
    }
}