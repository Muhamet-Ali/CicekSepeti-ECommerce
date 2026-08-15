using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly IFavoriteService _favoriteService;
        private readonly ICategoryService _categoryService;
        private readonly UserManager<ApplicationUser> _userManager;

        public FavoriteController(
            IFavoriteService favoriteService,
            ICategoryService categoryService,
            UserManager<ApplicationUser> userManager)
        {
            _favoriteService = favoriteService;
            _categoryService = categoryService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var favorites = await _favoriteService.GetUserFavoritesAsync(userId);

            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.Where(c => c.IsActive).ToList();

            return View(favorites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int productId, string? returnUrl = null)
        {
            var userId = _userManager.GetUserId(User)!;
            var result = await _favoriteService.ToggleAsync(userId, productId);

            if (!result.Success)
            {
                TempData["Error"] = result.ErrorMessage ?? "Favori islemi tamamlanamadi.";
            }
            else
            {
                TempData["Success"] = result.IsFavorite
                    ? "Urun favorilere eklendi."
                    : "Urun favorilerden cikarildi.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
