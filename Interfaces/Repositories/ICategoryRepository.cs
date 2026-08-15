using CicekSepeti.Models;

namespace CicekSepeti.Interfaces.Repositories
{
    // Sadece DB CRUD. Is mantigi burada YOK, Service katmaninda.
    public interface ICategoryRepository
    {
        // Tum kategoriler (urunleriyle birlikte -> ProductCount icin)
        Task<List<Category>> GetAllAsync();

        // Tek kategori (urunleriyle birlikte)
        Task<Category?> GetByIdAsync(int id);

        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);

        // Slug benzersiz mi? (guncellemede kendi Id'sini haric tutmak icin excludeId)
        Task<bool> SlugExistsAsync(string slug, int? excludeId = null);

        // Silmeden once: bu kategoriye bagli urun var mi? (FK Restrict)
        Task<bool> HasProductsAsync(int categoryId);
    }
}
