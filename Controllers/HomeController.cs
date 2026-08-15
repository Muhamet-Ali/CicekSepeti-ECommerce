using System.Diagnostics;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly IFavoriteService _favoriteService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ILogger<HomeController> logger,
            ICategoryService categoryService,
            IProductService productService,
            IFavoriteService favoriteService,
            UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _categoryService = categoryService;
            _productService = productService;
            _favoriteService = favoriteService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // Layout'taki kategori menusu icin: sadece aktif kategoriler (Id + Name)
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.Where(c => c.IsActive).ToList();

            // One cikan urunler: aktif urunlerden ilk 8 (Model olarak gider)
            var products = await _productService.GetAllAsync();
            var featured = products.Where(p => p.IsActive).Take(8).ToList();
            await _favoriteService.MarkFavoritesAsync(featured, _userManager.GetUserId(User));

            return View(featured);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
