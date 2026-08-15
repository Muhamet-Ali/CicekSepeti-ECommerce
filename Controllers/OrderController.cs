using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Controllers
{
    // Musteri tarafi: giris yapan kullanici kendi siparislerini gorur.
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(
            IOrderService orderService,
            ICartService cartService,
            UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _cartService = cartService;
            _userManager = userManager;
        }

        // GET: /Order  -> "Siparislerim"
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var orders = await _orderService.GetByUserAsync(userId);
            return View(orders);
        }

        // GET: /Order/Details/5  -> sadece kendi siparisi
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            var userId = _userManager.GetUserId(User);

            // Siparis yoksa ya da baskasina aitse erisimi engelle
            if (order == null || order.UserId != userId)
            {
                TempData["Error"] = "Siparis bulunamadi.";
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }

        // POST: /Order/Create -> sepetten siparis olusturur
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DTOs.Order.OrderCreateDto dto)
        {
            dto.CartItems = _cartService.GetCart();

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Lutfen siparis bilgilerini kontrol edin.";
                return RedirectToAction("Index", "Cart");
            }

            var userId = _userManager.GetUserId(User);
            var (success, orderId, error) = await _orderService.CreateAsync(dto, userId);
            if (!success)
            {
                TempData["Error"] = error ?? "Siparis olusturulamadi.";
                return RedirectToAction("Index", "Cart");
            }

            _cartService.ClearCart();
            TempData["Success"] = "Siparisiniz alindi.";

            if (User.Identity?.IsAuthenticated == true && orderId.HasValue)
                return RedirectToAction(nameof(Details), new { id = orderId.Value });

            return RedirectToAction("Index", "Home");
        }
    }
}
