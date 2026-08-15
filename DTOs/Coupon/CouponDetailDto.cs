namespace CicekSepeti.DTOs.Coupon
{
    // Tek kayit detayi
    public class CouponDetailDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public int DiscountPercentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        // Kuponun gecerli oldugu urunlerin adlari (gosterim icin)
        public List<string> ProductNames { get; set; } = new();
    }
}
