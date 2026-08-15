using CicekSepeti.Data;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Models;
using Microsoft.EntityFrameworkCore;

namespace CicekSepeti.Repositories
{
    public class CouponRepository : ICouponRepository
    {
        private readonly AppDbContext _context;

        public CouponRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Coupon>> GetAllAsync()
        {
            return await _context.Coupons
                .Include(c => c.CouponProducts)
                .OrderByDescending(c => c.StartDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Coupon?> GetByIdAsync(int id)
        {
            return await _context.Coupons
                .Include(c => c.CouponProducts)
                    .ThenInclude(cp => cp.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(Coupon coupon)
        {
            await _context.Coupons.AddAsync(coupon);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Coupon coupon, List<int> productIds)
        {
            // Tracked kuponu mevcut urun baglantilariyla yukle
            var existing = await _context.Coupons
                .Include(c => c.CouponProducts)
                .FirstOrDefaultAsync(c => c.Id == coupon.Id);
            if (existing == null) return;

            // Scalar alanlari guncelle
            existing.Code = coupon.Code;
            existing.DiscountPercentage = coupon.DiscountPercentage;
            existing.StartDate = coupon.StartDate;
            existing.EndDate = coupon.EndDate;
            existing.IsActive = coupon.IsActive;

            // Urun baglantilarini senkronize et (eskileri sil, secilenleri ekle)
            existing.CouponProducts.Clear();
            foreach (var pid in productIds.Distinct())
                existing.CouponProducts.Add(new CouponProduct { ProductId = pid });

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon != null)
            {
                _context.Coupons.Remove(coupon);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            var query = _context.Coupons.Where(c => c.Code == code);

            if (excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);

            var count = await query.CountAsync();
            return count > 0;
        }

        public async Task<List<Coupon>> GetActiveByProductAsync(int productId)
        {
            var today = DateTime.Now.Date;

            // Once urune bagli kuponlari getir (int karsilastirma -> SQL'e cevrilir).
            // Oracle'da bool kolonu (IsActive) WHERE predicate'inde kullanmak
            // InvalidCastException (Int32->Boolean) verir; bu yuzden IsActive + tarih
            // filtresini bellekte uyguluyoruz (urun basina kupon sayisi az).
            var coupons = await _context.Coupons
                .Where(c => c.CouponProducts.Any(cp => cp.ProductId == productId))
                .AsNoTracking()
                .ToListAsync();

            return coupons
                .Where(c => c.IsActive && c.StartDate.Date <= today && c.EndDate.Date >= today)
                .OrderByDescending(c => c.DiscountPercentage)
                .ToList();
        }

        public async Task<Coupon?> GetByCodeAsync(string code)
        {
            return await _context.Coupons
                .Include(c => c.CouponProducts)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == code);
        }
    }
}
