using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Controllers
{
    // Storefront (musteri tarafi) kategori sayfasi. Admin tarafindaki
    // Areas/Admin/Controllers/CategoryController ile karistirma.
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly IFavoriteService _favoriteService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CategoryController(
            ICategoryService categoryService,
            IProductService productService,
            IFavoriteService favoriteService,
            UserManager<ApplicationUser> userManager)
        {
            _categoryService = categoryService;
            _productService = productService;
            _favoriteService = favoriteService;
            _userManager = userManager;
        }

        // GET: /Category/Products/5  -> secilen kategorinin urunleri
        public async Task<IActionResult> Products(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
            {
                TempData["Error"] = "Kategori bulunamadi.";
                return RedirectToAction("Index", "Home");
            }

            // Layout'taki ust kategori menusu icin (bu sayfada da dolu olmali)
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.Where(c => c.IsActive).ToList();
            ViewBag.CategoryName = category.Name;

            // Sadece aktif urunler musteriye gosterilir
            var products = await _productService.GetByCategoryAsync(id);
            var activeProducts = products.Where(p => p.IsActive).ToList();
            await _favoriteService.MarkFavoritesAsync(activeProducts, _userManager.GetUserId(User));

            return View(activeProducts);
        }
    }
}
