namespace CicekSepeti.DTOs.Product
{
    // Listeleme sayfasi icin hafif DTO
    public class ProductListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsFavorite { get; set; }
        public string CategoryName { get; set; } = string.Empty;  // JOIN ile gelir
    }
}
