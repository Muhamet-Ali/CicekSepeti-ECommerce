using CicekSepeti.DTOs.Product;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;

namespace CicekSepeti.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository _favoriteRepository;
        private readonly IProductRepository _productRepository;

        public FavoriteService(IFavoriteRepository favoriteRepository, IProductRepository productRepository)
        {
            _favoriteRepository = favoriteRepository;
            _productRepository = productRepository;
        }

        public async Task<List<ProductListDto>> GetUserFavoritesAsync(string userId)
        {
            var favorites = await _favoriteRepository.GetByUserAsync(userId);

            return favorites
                .Where(f => f.Product.IsActive)
                .Select(f => new ProductListDto
                {
                    Id = f.Product.Id,
                    Name = f.Product.Name,
                    Price = f.Product.Price,
                    Stock = f.Product.Stock,
                    ImageUrl = f.Product.ImageUrl,
                    IsActive = f.Product.IsActive,
                    IsFavorite = true,
                    CategoryName = f.Product.Category?.Name ?? string.Empty
                })
                .ToList();
        }

        public async Task MarkFavoritesAsync(List<ProductListDto> products, string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId) || products.Count == 0)
            {
                return;
            }

            var favoriteProductIds = await _favoriteRepository.GetProductIdsByUserAsync(userId);
            var favoriteSet = favoriteProductIds.ToHashSet();

            foreach (var product in products)
            {
                product.IsFavorite = favoriteSet.Contains(product.Id);
            }
        }

        public async Task MarkFavoriteAsync(ProductDetailDto product, string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            product.IsFavorite = await _favoriteRepository.ExistsAsync(userId, product.Id);
        }

        public async Task<bool> IsFavoriteAsync(string userId, int productId)
        {
            return await _favoriteRepository.ExistsAsync(userId, productId);
        }

        public async Task<(bool Success, bool IsFavorite, string? ErrorMessage)> ToggleAsync(string userId, int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null || !product.IsActive)
            {
                return (false, false, "Urun bulunamadi.");
            }

            var favorite = await _favoriteRepository.GetAsync(userId, productId);
            if (favorite != null)
            {
                await _favoriteRepository.DeleteAsync(favorite);
                return (true, false, null);
            }

            await _favoriteRepository.AddAsync(new Favorite
            {
                UserId = userId,
                ProductId = productId,
                CreatedAt = DateTime.Now
            });

            return (true, true, null);
        }
    }
}
