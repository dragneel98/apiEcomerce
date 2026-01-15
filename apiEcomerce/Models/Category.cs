namespace apiEcomerce.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string Name { get; set; } = null!;

        // Relaciones
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
