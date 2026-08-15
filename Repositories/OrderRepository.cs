using CicekSepeti.Data;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Models;
using Microsoft.EntityFrameworkCore;

namespace CicekSepeti.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.OrderItems)   // ItemCount icin
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.User)         // kullanici email'i icin
                .OrderByDescending(o => o.Id)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Order>> GetByUserAsync(string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.Id)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetOrderCountByUserAsync()
        {
            return await _context.Orders
                .Where(o => o.UserId != null)
                .GroupBy(o => o.UserId!)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count);
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)   // urun adi icin
                .Include(o => o.User)                // kullanici email'i icin
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Product>> GetProductsForOrderAsync(IEnumerable<int> productIds)
        {
            var ids = productIds.Distinct().ToList();
            return await _context.Products
                .Where(p => ids.Contains(p.Id))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task AddWithStockUpdateAsync(Order order, IReadOnlyDictionary<int, int> quantities)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var productIds = quantities.Keys.ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            foreach (var item in quantities)
            {
                var product = products.FirstOrDefault(p => p.Id == item.Key);
                if (product == null || !product.IsActive)
                    throw new InvalidOperationException("Sepette gecersiz urun var.");

                if (product.Stock < item.Value)
                    throw new InvalidOperationException($"{product.Name} icin yeterli stok yok.");

                product.Stock -= item.Value;
            }

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task UpdateAsync(Order order)
        {
            // Sadece Order kolonlarini guncelle; OrderItems/Product navigasyonlarini
            // "Modified" isaretleme (Update() tum grafigi isaretlerdi).
            _context.Entry(order).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
