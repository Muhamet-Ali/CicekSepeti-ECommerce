using System.ComponentModel.DataAnnotations;

namespace CicekSepeti.DTOs.Product
{
    // Urun guncelleme formu (Id var)
    public class ProductUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Urun adi zorunludur")]
        [StringLength(200, ErrorMessage = "Urun adi en fazla 200 karakter olabilir")]
        [Display(Name = "Urun Adi")]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Aciklama en fazla 2000 karakter olabilir")]
        [Display(Name = "Aciklama")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fiyat zorunludur")]
        [Range(0.01, 999999.99, ErrorMessage = "Fiyat 0'dan buyuk olmalidir")]
        [Display(Name = "Fiyat ()")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stok zorunludur")]
        [Range(0, int.MaxValue, ErrorMessage = "Stok negatif olamaz")]
        [Display(Name = "Stok")]
        public int Stock { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir kategori seciniz")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; }

        // Mevcut gorselin yolu (yeni dosya secilmezse korunur)
        public string? ExistingImageUrl { get; set; }

        // Yeni gorsel secilirse eskisinin yerine gecer (opsiyonel)
        [Display(Name = "Yeni Gorsel (opsiyonel)")]
        public IFormFile? ImageFile { get; set; }
    }
}
