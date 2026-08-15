using CicekSepeti.DTOs.Coupon;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;

namespace CicekSepeti.Services
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepository _repository;

        public CouponService(ICouponRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CouponListDto>> GetAllAsync()
        {
            var coupons = await _repository.GetAllAsync();
            return coupons.Select(c => new CouponListDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                ProductCount = c.CouponProducts.Count
            }).ToList();
        }

        public async Task<CouponDetailDto?> GetByIdAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null) return null;

            return new CouponDetailDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                ProductNames = c.CouponProducts.Select(cp => cp.Product.Name).ToList()
            };
        }

        public async Task<CouponUpdateDto?> GetForEditAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null) return null;

            return new CouponUpdateDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                SelectedProductIds = c.CouponProducts.Select(cp => cp.ProductId).ToList()
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateAsync(CouponCreateDto dto)
        {
            var code = dto.Code.Trim().ToUpperInvariant();

            if (dto.EndDate < dto.StartDate)
                return (false, "Bitis tarihi baslangic tarihinden once olamaz.");

            if (await _repository.CodeExistsAsync(code))
                return (false, $"'{code}' kupon kodu zaten kullaniliyor.");

            var coupon = new Coupon
            {
                Code = code,
                DiscountPercentage = dto.DiscountPercentage,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = dto.IsActive,
                CouponProducts = dto.SelectedProductIds.Distinct()
                    .Select(pid => new CouponProduct { ProductId = pid }).ToList()
            };

            await _repository.AddAsync(coupon);
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(CouponUpdateDto dto)
        {
            var coupon = await _repository.GetByIdAsync(dto.Id);
            if (coupon == null)
                return (false, "Guncellenecek kupon bulunamadi.");

            var code = dto.Code.Trim().ToUpperInvariant();

            if (dto.EndDate < dto.StartDate)
                return (false, "Bitis tarihi baslangic tarihinden once olamaz.");

            if (await _repository.CodeExistsAsync(code, dto.Id))
                return (false, $"'{code}' kupon kodu baska bir kuponda kullaniliyor.");

            var updated = new Coupon
            {
                Id = dto.Id,
                Code = code,
                DiscountPercentage = dto.DiscountPercentage,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = dto.IsActive
            };

            await _repository.UpdateAsync(updated, dto.SelectedProductIds);
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(int id)
        {
            var coupon = await _repository.GetByIdAsync(id);
            if (coupon == null)
                return (false, "Silinecek kupon bulunamadi.");

            await _repository.DeleteAsync(id);
            return (true, null);
        }

        public async Task<List<CouponListDto>> GetActiveByProductAsync(int productId)
        {
            var coupons = await _repository.GetActiveByProductAsync(productId);
            return coupons.Select(c => new CouponListDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task<AppliedCouponDto?> GetActiveByCodeAsync(string code)
        {
            var normalized = (code ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(normalized)) return null;

            var coupon = await _repository.GetByCodeAsync(normalized);
            if (coupon == null) return null;

            // IsActive + tarih kontrolu bellekte (Oracle bool-in-where sorunundan kacinmak icin)
            var today = DateTime.Now.Date;
            if (!coupon.IsActive || coupon.StartDate.Date > today || coupon.EndDate.Date < today)
                return null;

            return new AppliedCouponDto
            {
                Code = coupon.Code,
                DiscountPercentage = coupon.DiscountPercentage,
                ProductIds = coupon.CouponProducts.Select(cp => cp.ProductId).ToList()
            };
        }
    }
}
