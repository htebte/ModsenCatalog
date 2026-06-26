using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.DataAccess.Configurations;

public class ProductPriceHistoryConfiguration : IEntityTypeConfiguration<ProductPriceHistory>
{
    public void Configure(EntityTypeBuilder<ProductPriceHistory> builder)
    {
        builder.ToTable("ProductPriceHistories");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.OldPrice).HasPrecision(18, 2).IsRequired();
        builder.Property(h => h.NewPrice).HasPrecision(18, 2).IsRequired();
        builder.Property(h => h.ChangeDate).HasDefaultValueSql("NOW()");

        builder.HasOne(h => h.Product)
            .WithMany(p => p.PriceHistories)
            .HasForeignKey(h => h.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}