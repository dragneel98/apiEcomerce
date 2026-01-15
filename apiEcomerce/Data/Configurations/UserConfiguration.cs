using apiEcomerce.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apiEcomerce.Data.Configurations
{
    public class UserConfiguration
    {
        public void Configure(EntityTypeBuilder<User> entity)
        {
            // Primary Key
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.FullName).IsRequired().ValueGeneratedOnAdd();

            // Relationship: User (1) -> Orders (N)
            entity.HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId)
                //restrict evitar que elimine user si tiene ordenes
                //cascade elimina las ordenes si eliminas el user
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

