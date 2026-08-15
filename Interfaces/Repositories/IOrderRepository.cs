using CicekSepeti.Models;

namespace CicekSepeti.Interfaces.Repositories
{
    // Sadece DB CRUD. Is mantigi Service katmaninda.
    public interface IOrderRepository
    {
        // Kalemleriyle birlikte (ItemCount icin)
        Task<List<Order>> GetAllAsync();

        // Belirli bir kullanicinin siparisleri (Siparislerim + admin kullanici detayi)
        Task<List<Order>> GetByUserAsync(string userId);

        // Kullanici basina siparis sayisi (admin kullanici listesi icin) -> userId : adet
        Task<Dictionary<string, int>> GetOrderCountByUserAsync();

        // Kalemleri + urunleriyle birlikte (detay icin)
        Task<Order?> GetByIdAsync(int id);

        // Siparis olusturma oncesi urunleri kontrol etmek icin
        Task<List<Product>> GetProductsForOrderAsync(IEnumerable<int> productIds);

        // Yeni siparis (musteri tarafi kullanacak)
        Task AddAsync(Order order);

        // Yeni siparisi kaydeder ve stoklari ayni transaction icinde dusurur
        Task AddWithStockUpdateAsync(Order order, IReadOnlyDictionary<int, int> quantities);

        // Durum guncelleme vb. icin
        Task UpdateAsync(Order order);
    }
}
