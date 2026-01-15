using apiEcomerce.Models; 
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> entity)
    {
        // Primary Key
        entity.HasKey(oi => oi.OrderItemId);

        entity.Property(oi => oi.OrderItemId)
            .ValueGeneratedOnAdd();

        // Properties
        entity.Property(oi => oi.Quantity)
            .IsRequired();

        entity.Property(oi => oi.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        // Relationship: Order (1) -> OrderItems (N)
        entity.HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationship: Product (1) -> OrderItems (N)
        entity.HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
