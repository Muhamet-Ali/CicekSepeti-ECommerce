using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Controllers
{
    // Storefront sepet. Session tabanli (ICartService).
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CartController(ICartService cartService, IProductService productService, ICategoryService categoryService)
        {
            _cartService = cartService;
            _productService = productService;
            _categoryService = categoryService;
        }

        // GET: /Cart  -> indirimli sepet gorunumu
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.Where(c => c.IsActive).ToList();

            var model = await _cartService.BuildCartViewModelAsync();
            return View(model);
        }

        // POST: /Cart/ApplyCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyCoupon(string code)
        {
            var (success, error) = await _cartService.ApplyCouponAsync(code ?? string.Empty);
            if (!success) TempData["Error"] = error;
            else TempData["Success"] = "Kupon uygulandi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/RemoveCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveCoupon()
        {
            _cartService.RemoveCoupon();
            TempData["Success"] = "Kupon kaldirildi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/AddToCart  (urun id + miktar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _productService.GetByIdAsync(productId);
            if (product == null || !product.IsActive)
            {
                TempData["Error"] = "Urun bulunamadi.";
                return RedirectToAction("Index", "Home");
            }

            if (quantity < 1) quantity = 1;

            _cartService.AddToCart(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity,
                ImageUrl = product.ImageUrl
            });

            TempData["Success"] = $"{product.Name} sepete eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Increase
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Increase(int productId)
        {
            _cartService.IncreaseQuantity(productId);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Decrease
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decrease(int productId)
        {
            _cartService.DecreaseQuantity(productId);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            _cartService.RemoveFromCart(productId);
            return RedirectToAction(nameof(Index));
        }
    }
}
