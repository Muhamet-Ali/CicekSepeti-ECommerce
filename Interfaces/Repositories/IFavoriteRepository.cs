using CicekSepeti.Models;

namespace CicekSepeti.Interfaces.Repositories
{
    public interface IFavoriteRepository
    {
        Task<List<Favorite>> GetByUserAsync(string userId);
        Task<List<int>> GetProductIdsByUserAsync(string userId);
        Task<Favorite?> GetAsync(string userId, int productId);
        Task<bool> ExistsAsync(string userId, int productId);
        Task AddAsync(Favorite favorite);
        Task DeleteAsync(Favorite favorite);
    }
}
