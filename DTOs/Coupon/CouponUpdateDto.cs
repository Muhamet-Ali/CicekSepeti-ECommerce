using System.ComponentModel.DataAnnotations;

namespace CicekSepeti.DTOs.Coupon
{
    // Guncelleme formu (Id var)
    public class CouponUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kupon kodu zorunludur")]
        [StringLength(50, ErrorMessage = "Kupon kodu en fazla 50 karakter olabilir")]
        [Display(Name = "Kupon Kodu")]
        public string Code { get; set; } = string.Empty;

        [Range(1, 100, ErrorMessage = "Indirim yuzdesi 1 ile 100 arasinda olmalidir")]
        [Display(Name = "Indirim Yuzdesi (%)")]
        public int DiscountPercentage { get; set; }

        [Required(ErrorMessage = "Baslangic tarihi zorunludur")]
        [Display(Name = "Baslangic Tarihi")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Bitis tarihi zorunludur")]
        [Display(Name = "Bitis Tarihi")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        // Kuponun gecerli olacagi urunlerin id'leri (checkbox listesinden gelir)
        [Display(Name = "Gecerli Urunler")]
        public List<int> SelectedProductIds { get; set; } = new();
    }
}
