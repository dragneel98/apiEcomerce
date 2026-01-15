namespace apiEcomerce.Models
{
    public class User {
        public int UserId { get; set; }

        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Type { get; set; } = null!; // Admin, Customer, etc.

        // Relaciones
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
