using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceMvc.PL.Controllers;

public class CategoriesController(ICategoryService categories) : Controller
{
    public async Task<IActionResult> Index() => View(await categories.GetAllAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var category = await categories.GetWithProductsAsync(id.Value);
        return category is null ? NotFound() : View(category);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (await categories.NameExistsAsync(category.Name))
            ModelState.AddModelError(nameof(Category.Name), "This category already exists.");

        if (!ModelState.IsValid) return View(category);

        await categories.CreateAsync(category);
        TempData["Success"] = $"Category '{category.Name}' was created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var category = await categories.GetByIdAsync(id.Value);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id) return BadRequest();

        if (await categories.NameExistsAsync(category.Name, id))
            ModelState.AddModelError(nameof(Category.Name), "This category already exists.");

        if (!ModelState.IsValid) return View(category);

        await categories.UpdateAsync(category);
        TempData["Success"] = $"Category '{category.Name}' was updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var category = await categories.GetWithProductsAsync(id.Value);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await categories.GetByIdAsync(id);
        if (category is null) return NotFound();

        if (!await categories.TryDeleteAsync(id))
        {
            TempData["Error"] = "Delete or move this category's products first.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = $"Category '{category.Name}' was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
