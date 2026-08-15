using System.Text;
using System.Text.RegularExpressions;
using CicekSepeti.DTOs.Category;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;

namespace CicekSepeti.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CategoryListDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();
            return categories.Select(c => new CategoryListDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                IsActive = c.IsActive,
                ProductCount = c.Products.Count
            }).ToList();
        }

        public async Task<CategoryDetailDto?> GetByIdAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null) return null;

            return new CategoryDetailDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                IsActive = c.IsActive,
                ProductCount = c.Products.Count
            };
        }

        public async Task<CategoryUpdateDto?> GetForEditAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null) return null;

            return new CategoryUpdateDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                IsActive = c.IsActive
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateAsync(CategoryCreateDto dto)
        {
            var slug = string.IsNullOrWhiteSpace(dto.Slug)
                ? GenerateSlug(dto.Name)
                : GenerateSlug(dto.Slug);

            if (string.IsNullOrEmpty(slug))
                return (false, "Gecerli bir slug uretilemedi. Lutfen kategori adini kontrol edin.");

            if (await _repository.SlugExistsAsync(slug))
                return (false, $"'{slug}' slug'i zaten kullaniliyor. Farkli bir ad veya slug girin.");

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Slug = slug,
                IsActive = dto.IsActive
            };

            await _repository.AddAsync(category);
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(CategoryUpdateDto dto)
        {
            var category = await _repository.GetByIdAsync(dto.Id);
            if (category == null)
                return (false, "Guncellenecek kategori bulunamadi.");

            var slug = string.IsNullOrWhiteSpace(dto.Slug)
                ? GenerateSlug(dto.Name)
                : GenerateSlug(dto.Slug);

            if (string.IsNullOrEmpty(slug))
                return (false, "Gecerli bir slug uretilemedi. Lutfen kategori adini kontrol edin.");

            if (await _repository.SlugExistsAsync(slug, dto.Id))
                return (false, $"'{slug}' slug'i baska bir kategoride kullaniliyor.");

            category.Name = dto.Name.Trim();
            category.Slug = slug;
            category.IsActive = dto.IsActive;

            await _repository.UpdateAsync(category);
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
                return (false, "Silinecek kategori bulunamadi.");

            // FK Restrict: icinde urun olan kategori silinemez
            if (await _repository.HasProductsAsync(id))
                return (false, "Bu kategoriye bagli urunler var. Once urunleri silin veya baska kategoriye tasiyin.");

            await _repository.DeleteAsync(id);
            return (true, null);
        }

        // "Sevgililer Gunu" -> "sevgililer-gunu"
        private static string GenerateSlug(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            var text = input.Trim().ToLowerInvariant();

            // Turkce karakterleri sadelestir
            text = text
                .Replace('c', 'c').Replace('g', 'g').Replace('i', 'i')
                .Replace('o', 'o').Replace('s', 's').Replace('u', 'u');

            // Aksanli karakterleri (varsa) ayikla
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in normalized)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch)
                    != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }
            text = sb.ToString().Normalize(NormalizationForm.FormC);

            // Harf/rakam disindakileri tireye cevir, fazla tireleri temizle
            text = Regex.Replace(text, @"[^a-z0-9]+", "-");
            text = Regex.Replace(text, @"-+", "-").Trim('-');

            return text;
        }
    }
}
