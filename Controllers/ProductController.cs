using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Controllers
{
    // Storefront (musteri tarafi) tum urunler sayfasi. Admin tarafindaki
    // Areas/Admin/Controllers/ProductController ile karistirma.
    public class ProductController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly ICouponService _couponService;
        private readonly IFavoriteService _favoriteService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductController(
            ICategoryService categoryService,
            IProductService productService,
            ICouponService couponService,
            IFavoriteService favoriteService,
            UserManager<ApplicationUser> userManager)
        {
            _categoryService = categoryService;
            _productService = productService;
            _couponService = couponService;
            _favoriteService = favoriteService;
            _userManager = userManager;
        }

        // GET: /Product  -> tum aktif urunler
        public async Task<IActionResult> Index()
        {
            // Layout'taki ust kategori menusu icin
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.Where(c => c.IsActive).ToList();

            // Sadece aktif urunler musteriye gosterilir
            var products = await _productService.GetAllAsync();
            var activeProducts = products.Where(p => p.IsActive).ToList();
            await _favoriteService.MarkFavoritesAsync(activeProducts, _userManager.GetUserId(User));

            return View(activeProducts);
        }

        // GET: /Product/Search?q=...
        // Layout arama kutusu icin urun adina gore kisa sonuc dondurur.
        [HttpGet]
        public async Task<IActionResult> Search(string? q)
        {
            var term = (q ?? string.Empty).Trim();
            if (term.Length < 2)
                return Json(Array.Empty<object>());

            var products = await _productService.GetAllAsync();
            var results = products
                .Where(p => p.IsActive && p.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Name)
                .Take(6)
                .Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    price = p.Price.ToString("N2"),
                    imageUrl = p.ImageUrl,
                    url = Url.Action(nameof(Detail), "Product", new { id = p.Id })
                })
                .ToList();

            return Json(results);
        }

        // GET: /Product/Detail/5  -> tek urun detayi
        public async Task<IActionResult> Detail(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null || !product.IsActive)
            {
                TempData["Error"] = "Urun bulunamadi.";
                return RedirectToAction(nameof(Index));
            }

            // Layout'taki ust kategori menusu icin
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.Where(c => c.IsActive).ToList();

            // Bu urune ait aktif/gecerli kuponlar
            ViewBag.Coupons = await _couponService.GetActiveByProductAsync(id);
            await _favoriteService.MarkFavoriteAsync(product, _userManager.GetUserId(User));

            return View(product);
        }
    }
}
