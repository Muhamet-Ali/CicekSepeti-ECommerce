using CicekSepeti.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserAdminService _userAdminService;
        private readonly IOrderService _orderService;

        public UserController(IUserAdminService userAdminService, IOrderService orderService)
        {
            _userAdminService = userAdminService;
            _orderService = orderService;
        }

        // GET: /Admin/User
        public async Task<IActionResult> Index()
        {
            var users = await _userAdminService.GetAllAsync();
            return View(users);
        }

        // GET: /Admin/User/Orders/{id}  -> secili kullanicinin siparisleri
        public async Task<IActionResult> Orders(string id)
        {
            var user = await _userAdminService.GetByIdAsync(id);
            if (user == null)
            {
                TempData["Error"] = "Kullanici bulunamadi.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["UserEmail"] = user.Email;
            var orders = await _orderService.GetByUserAsync(id);
            return View(orders);
        }

        // POST: /Admin/User/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var (success, error) = await _userAdminService.DeleteAsync(id);
            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Kullanici silindi. Siparisleri korundu.";

            return RedirectToAction(nameof(Index));
        }
    }
}
