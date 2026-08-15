namespace CicekSepeti.DTOs.Category
{
    // Listeleme sayfasi icin hafif DTO
    public class CategoryListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int ProductCount { get; set; }  // Bu kategoriye bagli urun sayisi
    }
}
