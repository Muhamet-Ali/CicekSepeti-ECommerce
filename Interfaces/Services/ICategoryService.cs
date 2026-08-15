using CicekSepeti.DTOs.Category;

namespace CicekSepeti.Interfaces.Services
{
    // Is kurallari burada. Repository'yi cagirir, DTO donusumu yapar.
    public interface ICategoryService
    {
        Task<List<CategoryListDto>> GetAllAsync();
        Task<CategoryDetailDto?> GetByIdAsync(int id);

        // Guncelleme formunu doldurmak icin (entity -> UpdateDto)
        Task<CategoryUpdateDto?> GetForEditAsync(int id);

        // Basarili olursa true; slug/isim cakismasi gibi kural ihlalinde
        // errorMessage doldurulur ve false doner.
        Task<(bool Success, string? ErrorMessage)> CreateAsync(CategoryCreateDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateAsync(CategoryUpdateDto dto);
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id);
    }
}
