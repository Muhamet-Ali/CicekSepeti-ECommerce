using System.ComponentModel.DataAnnotations;

namespace CicekSepeti.DTOs.Category
{
    // Kategori guncelleme formu (Id var)
    public class CategoryUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adi zorunludur")]
        [StringLength(150, ErrorMessage = "Kategori adi en fazla 150 karakter olabilir")]
        [Display(Name = "Kategori Adi")]
        public string Name { get; set; } = string.Empty;

        // Bos birakilirsa Service katmaninda Name'den otomatik uretilir
        [StringLength(150, ErrorMessage = "Slug en fazla 150 karakter olabilir")]
        [Display(Name = "Slug (URL)")]
        public string? Slug { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; }
    }
}
