using CicekSepeti.DTOs.Coupon;

namespace CicekSepeti.Interfaces.Services
{
    // Is kurallari burada. Repository'yi cagirir, DTO donusumu yapar.
    public interface ICouponService
    {
        Task<List<CouponListDto>> GetAllAsync();
        Task<CouponDetailDto?> GetByIdAsync(int id);

        // Guncelleme formunu doldurmak icin (entity -> UpdateDto)
        Task<CouponUpdateDto?> GetForEditAsync(int id);

        // Basarili olursa true; kod cakismasi / tarih hatasi gibi kural
        // ihlalinde errorMessage doldurulur ve false doner.
        Task<(bool Success, string? ErrorMessage)> CreateAsync(CouponCreateDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(CouponUpdateDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id);

        // Bir urune ait aktif/gecerli kuponlar (detay sayfasinda gosterilir)
        Task<List<CouponListDto>> GetActiveByProductAsync(int productId);

        // Koda gore aktif & tarihi gecerli kupon. Gecersiz/bulunamaz/suresi gecmisse null.
        Task<AppliedCouponDto?> GetActiveByCodeAsync(string code);
    }
}
