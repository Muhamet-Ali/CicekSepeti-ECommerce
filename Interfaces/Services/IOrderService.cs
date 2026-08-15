using CicekSepeti.DTOs.Order;

namespace CicekSepeti.Interfaces.Services
{
    // Is kurallari burada. Repository'yi cagirir, DTO donusumu yapar.
    public interface IOrderService
    {
        Task<List<OrderListDto>> GetAllAsync();
        Task<OrderDetailDto?> GetByIdAsync(int id);

        // Belirli bir kullanicinin siparis listesi
        Task<List<OrderListDto>> GetByUserAsync(string userId);

        // Sepetten yeni siparis olusturur. userId null ise misafir siparisi olur.
        Task<(bool Success, int? OrderId, string? ErrorMessage)> CreateAsync(OrderCreateDto dto, string? userId);

        // Sadece durum gunceller. Basarili (true, null); aksi halde (false, "mesaj")
        Task<(bool Success, string? ErrorMessage)> UpdateStatusAsync(OrderStatusUpdateDto dto);
    }
}
