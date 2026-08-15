using CicekSepeti.Data;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Models;
using Microsoft.EntityFrameworkCore;

namespace CicekSepeti.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name).Include(c=>c.Products)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Products)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
        {
            var query = _context.Categories.Where(c => c.Slug == slug);

            if (excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);

            var count = await query.CountAsync();
            return count > 0;
        }

        public async Task<bool> HasProductsAsync(int categoryId)
        {
            var count = await _context.Products
                .Where(p => p.CategoryId == categoryId)
                .CountAsync();
            return count > 0;
        }
    }
}
