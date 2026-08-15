using CicekSepeti.DTOs.Order;
using CicekSepeti.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: /Admin/Order
        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAllAsync();
            return View(orders);
        }

        // GET: /Admin/Order/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
            {
                TempData["Error"] = "Siparis bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // POST: /Admin/Order/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(OrderStatusUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Gecersiz durum bilgisi.";
                return RedirectToAction(nameof(Details), new { id = dto.Id });
            }

            var (success, error) = await _orderService.UpdateStatusAsync(dto);
            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Siparis durumu guncellendi.";

            return RedirectToAction(nameof(Details), new { id = dto.Id });
        }
    }
}
