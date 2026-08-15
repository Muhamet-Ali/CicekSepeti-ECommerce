using CicekSepeti.DTOs.Product;
using CicekSepeti.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CicekSepeti.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        // Form'daki kategori dropdown'unu doldurur
        private async Task PopulateCategoriesAsync(int? selectedId = null)
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
        }

        // GET: /Admin/Product
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        // GET: /Admin/Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Urun bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: /Admin/Product/Create
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesAsync();
            return View(new ProductCreateDto());
        }

        // POST: /Admin/Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync(dto.CategoryId);
                return View(dto);
            }

            var (success, error) = await _productService.CreateAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await PopulateCategoriesAsync(dto.CategoryId);
                return View(dto);
            }

            TempData["Success"] = "Urun basariyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _productService.GetForEditAsync(id);
            if (dto == null)
            {
                TempData["Error"] = "Duzenlenecek urun bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateCategoriesAsync(dto.CategoryId);
            return View(dto);
        }

        // POST: /Admin/Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync(dto.CategoryId);
                return View(dto);
            }

            var (success, error) = await _productService.UpdateAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await PopulateCategoriesAsync(dto.CategoryId);
                return View(dto);
            }

            TempData["Success"] = "Urun basariyla guncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Product/Delete/5  (onay sayfasi)
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Silinecek urun bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // POST: /Admin/Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _productService.DeleteAsync(id);
            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Urun basariyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
