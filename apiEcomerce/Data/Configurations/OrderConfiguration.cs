using apiEcomerce.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apiEcomerce.Data.Configurations
{
    public class OrderConfiguration
    {
        public void Configure(EntityTypeBuilder<Order> entity)
        {
            // Primary Key
            entity.HasKey(o => o.OrderId);

            entity.Property(o => o.OrderId)
                .ValueGeneratedOnAdd();

            // Properties
            entity.Property(o => o.OrderDate)
                .IsRequired();

            entity.Property(o => o.TotalAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            // Relationship: Order (N) -> User (1)
            entity.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship: Order (1) -> OrderItems (N)
            entity.HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
