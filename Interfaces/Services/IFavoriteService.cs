using CicekSepeti.DTOs.Product;

namespace CicekSepeti.Interfaces.Services
{
    public interface IFavoriteService
    {
        Task<List<ProductListDto>> GetUserFavoritesAsync(string userId);
        Task MarkFavoritesAsync(List<ProductListDto> products, string? userId);
        Task MarkFavoriteAsync(ProductDetailDto product, string? userId);
        Task<bool> IsFavoriteAsync(string userId, int productId);
        Task<(bool Success, bool IsFavorite, string? ErrorMessage)> ToggleAsync(string userId, int productId);
    }
}
