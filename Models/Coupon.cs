namespace CicekSepeti.Models
{
    // Indirim kuponu. Su an sadece admin tarafindan yonetilir (CRUD).
    // Sepette/siparizte uygulama (indirim hesabi) ayri bir adimda eklenecek.
    public class Coupon
    {
        public int Id { get; set; }

        // Kupon kodu (benzersiz) - orn. "BAHAR20"
        public string Code { get; set; } = string.Empty;

        // Indirim yuzdesi - CHECK: 1 ile 100 arasi
        public int DiscountPercentage { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

        // Bu kuponun gecerli oldugu urunler (ara tablo uzerinden)
        public ICollection<CouponProduct> CouponProducts { get; set; } = new List<CouponProduct>();
    }
}
