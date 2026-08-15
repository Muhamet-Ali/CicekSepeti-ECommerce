using System.Text.Json;
using CicekSepeti.DTOs.Cart;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;

namespace CicekSepeti.Services
{
    // Sepet ve uygulanan kupon, kullanici session'inda tutulur (DB'ye yazilmaz).
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICouponService _couponService;
        private const string CartSessionKey = "Cart";
        private const string CouponSessionKey = "CartCoupon";

        public CartService(IHttpContextAccessor httpContextAccessor, ICouponService couponService)
        {
            _httpContextAccessor = httpContextAccessor;
            _couponService = couponService;
        }

        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        // --- Sepet ---
        public List<CartItem> GetCart()
        {
            var json = Session.GetString(CartSessionKey);
            return string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart) =>
            Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));

        public void AddToCart(CartItem item)
        {
            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.ProductId == item.ProductId);
            if (existing != null) existing.Quantity += item.Quantity;
            else cart.Add(item);
            SaveCart(cart);
        }

        public void IncreaseQuantity(int productId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null) { item.Quantity++; SaveCart(cart); }
        }

        public void DecreaseQuantity(int productId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0) cart.Remove(item);
                SaveCart(cart);
            }
        }

        public void RemoveFromCart(int productId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null) { cart.Remove(item); SaveCart(cart); }
        }

        public void ClearCart()
        {
            Session.Remove(CartSessionKey);
            RemoveCoupon();
        }

        public int GetTotalCount() => GetCart().Sum(c => c.Quantity);

        public decimal GetTotalPrice() => GetCart().Sum(c => c.UnitPrice * c.Quantity);

        // --- Kupon ---
        public void RemoveCoupon() => Session.Remove(CouponSessionKey);

        private string? GetCouponCode() => Session.GetString(CouponSessionKey);

        public async Task<(bool Success, string? Error)> ApplyCouponAsync(string code)
        {
            var coupon = await _couponService.GetActiveByCodeAsync(code);
            if (coupon == null)
                return (false, "Gecersiz veya suresi gecmis kupon kodu.");

            var cart = GetCart();
            var covers = cart.Any(i => coupon.ProductIds.Contains(i.ProductId));
            if (!covers)
                return (false, "Bu kupon sepetindeki urunlerde gecerli degil.");

            Session.SetString(CouponSessionKey, coupon.Code);
            return (true, null);
        }

        // --- Indirimli gorunum ---
        public async Task<CartViewModel> BuildCartViewModelAsync()
        {
            var cart = GetCart();
            var vm = new CartViewModel();

            // Session'daki kuponu yeniden dogrula (suresi gecmis / silinmis olabilir)
            var code = GetCouponCode();
            var coupon = string.IsNullOrEmpty(code) ? null : await _couponService.GetActiveByCodeAsync(code);
            if (!string.IsNullOrEmpty(code) && coupon == null) RemoveCoupon();

            foreach (var item in cart)
            {
                var line = new CartLineDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    ImageUrl = item.ImageUrl,
                    UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                LineTotal = item.UnitPrice * item.Quantity
            };

            var availableCoupons = await _couponService.GetActiveByProductAsync(item.ProductId);
            line.AvailableCoupons = availableCoupons.Select(c => new CartCouponHintDto
            {
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage
            }).ToList();

            if (coupon != null && coupon.ProductIds.Contains(item.ProductId))
            {
                line.CouponApplied = true;
                line.LineDiscount = line.LineTotal * coupon.DiscountPercentage / 100m;
            }

                vm.Items.Add(line);
            }

            vm.Subtotal = vm.Items.Sum(i => i.LineTotal);
            vm.Discount = vm.Items.Sum(i => i.LineDiscount);
            vm.Total = vm.Subtotal - vm.Discount;
            vm.TotalCount = vm.Items.Sum(i => i.Quantity);

            if (coupon != null && vm.Discount > 0)
            {
                vm.AppliedCouponCode = coupon.Code;
                vm.CouponPercentage = coupon.DiscountPercentage;
            }

            return vm;
        }
    }
}
