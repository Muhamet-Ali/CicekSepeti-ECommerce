using CicekSepeti.Models;

namespace CicekSepeti.Interfaces.Repositories
{
    // Sadece DB CRUD. Is mantigi burada YOK, Service katmaninda.
    public interface ICouponRepository
    {
        // CouponProducts (ve Product) dahil yuklenir -> urun adlari / sayisi icin
        Task<List<Coupon>> GetAllAsync();
        Task<Coupon?> GetByIdAsync(int id);

        // coupon.CouponProducts dolu gelir; EF ara tabloya otomatik yazar
        Task AddAsync(Coupon coupon);

        // Scalar alanlari gunceller VE urun baglantilarini senkronlar
        Task UpdateAsync(Coupon coupon, List<int> productIds);

        Task DeleteAsync(int id);

        // Kupon kodu benzersiz mi? (guncellemede kendi Id'sini haric tutmak icin excludeId)
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);

        // Bir urune bagli, aktif ve tarihi gecerli kuponlar (urun detay sayfasi icin)
        Task<List<Coupon>> GetActiveByProductAsync(int productId);

        // Koda gore kupon (kapsadigi urunlerle birlikte). Bulunamazsa null.
        Task<Coupon?> GetByCodeAsync(string code);
    }
}
