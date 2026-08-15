using CicekSepeti.DTOs.Cart;
using CicekSepeti.Models;

namespace CicekSepeti.Interfaces.Services
{
    // Session tabanli sepet + kupon. DB I/O olmayan islemler senkron;
    // kupon dogrulama/indirim hesabi (DB'ye bakar) async.
    public interface ICartService
    {
        List<CartItem> GetCart();
        void AddToCart(CartItem item);        // varsa miktari artirir, yoksa ekler
        void IncreaseQuantity(int productId);
        void DecreaseQuantity(int productId); // 0'a inince urunden cikarir
        void RemoveFromCart(int productId);
        void ClearCart();                      // sepeti + uygulanan kuponu temizler
        int GetTotalCount();
        decimal GetTotalPrice();

        // Kupon
        Task<(bool Success, string? Error)> ApplyCouponAsync(string code);
        void RemoveCoupon();

        // Indirim hesaplanmis sepet gorunumu
        Task<CartViewModel> BuildCartViewModelAsync();
    }
}
