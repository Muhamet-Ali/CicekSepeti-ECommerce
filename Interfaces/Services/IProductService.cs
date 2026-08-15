using CicekSepeti.DTOs.Product;

namespace CicekSepeti.Interfaces.Services
{
    // Is kurallari + gorsel yukleme burada. Repository'yi cagirir, DTO donusumu yapar.
    public interface IProductService
    {
        Task<List<ProductListDto>> GetAllAsync();

        // Belirli bir kategorinin urunleri (storefront kategori sayfasi icin)
        Task<List<ProductListDto>> GetByCategoryAsync(int categoryId);

        Task<ProductDetailDto?> GetByIdAsync(int id);

        // Guncelleme formunu doldurmak icin (entity -> UpdateDto)
        Task<ProductUpdateDto?> GetForEditAsync(int id);

        // Basarili olursa (true, null); kural ihlalinde (false, "mesaj")
        Task<(bool Success, string? ErrorMessage)> CreateAsync(ProductCreateDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(ProductUpdateDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id);
    }
}
