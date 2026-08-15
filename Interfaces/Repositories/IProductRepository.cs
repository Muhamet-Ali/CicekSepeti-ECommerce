using CicekSepeti.Models;

namespace CicekSepeti.Interfaces.Repositories
{
    // Sadece DB CRUD. Is mantigi Service katmaninda.
    public interface IProductRepository
    {
        // Kategorisiyle birlikte (CategoryName icin Include)
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<List<Product>> GetByCategoryAsync(int categoryId);

        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);

        // Urun adi benzersiz mi? (Products.Name UNIQUE — odev gereksinimi)
        // excludeId: guncellemede kendi kaydini haric tutmak icin
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
    }
}
