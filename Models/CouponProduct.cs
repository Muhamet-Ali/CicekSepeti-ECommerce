namespace CicekSepeti.Models
{
    // Kupon <-> Urun ara tablosu (coktan-coga).
    // Bir kupon birden cok urunde gecerli olabilir; bir urun birden cok kuponda yer alabilir.
    // Birlesik anahtar: (CouponId, ProductId) -> AppDbContext.OnModelCreating'de tanimlanir.
    public class CouponProduct
    {
        public int CouponId { get; set; }
        public Coupon Coupon { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
