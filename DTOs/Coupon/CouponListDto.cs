namespace CicekSepeti.DTOs.Coupon
{
    // Listeleme sayfasi (hafif)
    public class CouponListDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public int DiscountPercentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        // Kupon kac urunde gecerli (liste gosterimi icin)
        public int ProductCount { get; set; }
    }
}
