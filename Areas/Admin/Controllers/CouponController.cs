using CicekSepeti.DTOs.Coupon;
using CicekSepeti.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CouponController : Controller
    {
        private readonly ICouponService _couponService;
        private readonly IProductService _productService;

        public CouponController(ICouponService couponService, IProductService productService)
        {
            _couponService = couponService;
            _productService = productService;
        }

        // Create/Edit formundaki urun checkbox listesini doldurmak icin
        private async Task LoadProductsAsync()
        {
            ViewBag.Products = await _productService.GetAllAsync();
        }

        // GET: /Admin/Coupon
        public async Task<IActionResult> Index()
        {
            var coupons = await _couponService.GetAllAsync();
            return View(coupons);
        }

        // GET: /Admin/Coupon/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var coupon = await _couponService.GetByIdAsync(id);
            if (coupon == null)
            {
                TempData["Error"] = "Kupon bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            return View(coupon);
        }

        // GET: /Admin/Coupon/Create
        public async Task<IActionResult> Create()
        {
            await LoadProductsAsync();
            return View(new CouponCreateDto());
        }

        // POST: /Admin/Coupon/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CouponCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                return View(dto);
            }

            var (success, error) = await _couponService.CreateAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await LoadProductsAsync();
                return View(dto);
            }

            TempData["Success"] = "Kupon basariyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Coupon/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _couponService.GetForEditAsync(id);
            if (dto == null)
            {
                TempData["Error"] = "Duzenlenecek kupon bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            await LoadProductsAsync();
            return View(dto);
        }

        // POST: /Admin/Coupon/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CouponUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                return View(dto);
            }

            var (success, error) = await _couponService.UpdateAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await LoadProductsAsync();
                return View(dto);
            }

            TempData["Success"] = "Kupon basariyla guncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Coupon/Delete/5  (onay sayfasi)
        public async Task<IActionResult> Delete(int id)
        {
            var coupon = await _couponService.GetByIdAsync(id);
            if (coupon == null)
            {
                TempData["Error"] = "Silinecek kupon bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            return View(coupon);
        }

        // POST: /Admin/Coupon/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _couponService.DeleteAsync(id);
            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Kupon basariyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
