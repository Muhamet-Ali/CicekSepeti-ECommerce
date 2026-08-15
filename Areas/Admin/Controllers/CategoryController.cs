using CicekSepeti.DTOs.Category;
using CicekSepeti.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CicekSepeti.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: /Admin/Category
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();
            return View(categories);
        }

        // GET: /Admin/Category/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
            {
                TempData["Error"] = "Kategori bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: /Admin/Category/Create
        public IActionResult Create()
        {
            return View(new CategoryCreateDto());
        }

        // POST: /Admin/Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var (success, error) = await _categoryService.CreateAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(dto);
            }

            TempData["Success"] = "Kategori basariyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Category/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _categoryService.GetForEditAsync(id);
            if (dto == null)
            {
                TempData["Error"] = "Duzenlenecek kategori bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }

        // POST: /Admin/Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var (success, error) = await _categoryService.UpdateAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(dto);
            }

            TempData["Success"] = "Kategori basariyla guncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Category/Delete/5  (onay sayfasi)
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
            {
                TempData["Error"] = "Silinecek kategori bulunamadi.";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // POST: /Admin/Category/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _categoryService.DeleteAsync(id);
            if (!success)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Kategori basariyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
