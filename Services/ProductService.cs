using CicekSepeti.DTOs.Product;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;

namespace CicekSepeti.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IWebHostEnvironment _env;

        // Izin verilen gorsel uzantilari ve max boyut (5 MB)
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024;

        public ProductService(IProductRepository repository, IWebHostEnvironment env)
        {
            _repository = repository;
            _env = env;
        }

        public async Task<List<ProductListDto>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();
            return products.Select(p => new ProductListDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CategoryName = p.Category?.Name ?? string.Empty
            }).ToList();
        }

        public async Task<List<ProductListDto>> GetByCategoryAsync(int categoryId)
        {
            var products = await _repository.GetByCategoryAsync(categoryId);
            return products.Select(p => new ProductListDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CategoryName = p.Category?.Name ?? string.Empty
            }).ToList();
        }

        public async Task<ProductDetailDto?> GetByIdAsync(int id)
        {
            var p = await _repository.GetByIdAsync(id);
            if (p == null) return null;

            return new ProductDetailDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? string.Empty
            };
        }

        public async Task<ProductUpdateDto?> GetForEditAsync(int id)
        {
            var p = await _repository.GetByIdAsync(id);
            if (p == null) return null;

            return new ProductUpdateDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryId = p.CategoryId,
                IsActive = p.IsActive,
                ExistingImageUrl = p.ImageUrl
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateAsync(ProductCreateDto dto)
        {
            var name = dto.Name.Trim();

            if (await _repository.NameExistsAsync(name))
                return (false, $"'{name}' adinda bir urun zaten var. Farkli bir ad girin.");

            // Gorsel dogrulama (varsa)
            var (imageOk, imageError) = ValidateImage(dto.ImageFile);
            if (!imageOk) return (false, imageError);

            var imageUrl = dto.ImageFile != null
                ? await SaveImageAsync(dto.ImageFile)
                : string.Empty;

            var product = new Product
            {
                Name = name,
                Description = dto.Description?.Trim() ?? string.Empty,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId,
                IsActive = dto.IsActive,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.Now
            };

            await _repository.AddAsync(product);
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(ProductUpdateDto dto)
        {
            var product = await _repository.GetByIdAsync(dto.Id);
            if (product == null)
                return (false, "Guncellenecek urun bulunamadi.");

            var name = dto.Name.Trim();

            if (await _repository.NameExistsAsync(name, dto.Id))
                return (false, $"'{name}' adinda baska bir urun var.");

            var (imageOk, imageError) = ValidateImage(dto.ImageFile);
            if (!imageOk) return (false, imageError);

            product.Name = name;
            product.Description = dto.Description?.Trim() ?? string.Empty;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.CategoryId = dto.CategoryId;
            product.IsActive = dto.IsActive;

            // Yeni gorsel secildiyse: kaydet, eskisini sil
            if (dto.ImageFile != null)
            {
                var oldImage = product.ImageUrl;
                product.ImageUrl = await SaveImageAsync(dto.ImageFile);
                DeleteImage(oldImage);
            }

            await _repository.UpdateAsync(product);
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                return (false, "Silinecek urun bulunamadi.");

            await _repository.DeleteAsync(id);
            DeleteImage(product.ImageUrl);   // diskteki gorseli de temizle
            return (true, null);
        }

        // --- Yardimci metodlar ---

        private static (bool Ok, string? Error) ValidateImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return (true, null);   // gorsel opsiyonel

            if (file.Length > MaxFileSize)
                return (false, "Gorsel boyutu en fazla 5 MB olabilir.");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return (false, "Gecersiz dosya turu. Izin verilenler: jpg, jpeg, png, webp.");

            return (true, null);
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
            var fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/products/{fileName}";
        }

        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return;

            var relative = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath, relative);

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
