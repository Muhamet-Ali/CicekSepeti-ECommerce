namespace CicekSepeti.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;  // /uploads/products/guid.jpg
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // Bu urunun yer aldigi kuponlar (ara tablo uzerinden)
        public ICollection<CouponProduct> CouponProducts { get; set; } = new List<CouponProduct>();

        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
