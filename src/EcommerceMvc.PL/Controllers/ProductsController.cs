using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceMvc.PL.Controllers;

public class ProductsController(IProductService products, ICategoryService categories) : Controller
{
    public async Task<IActionResult> Index() => View(await products.GetAllAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var product = await products.GetWithCategoryAsync(id.Value);
        return product is null ? NotFound() : View(product);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        ModelState.Remove(nameof(Product.Category));
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(product.CategoryId);
            return View(product);
        }

        await products.CreateAsync(product);
        TempData["Success"] = $"Product '{product.Name}' was created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var product = await products.GetByIdAsync(id.Value);
        if (product is null) return NotFound();

        await LoadCategoriesAsync(product.CategoryId);
        return View(product);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return BadRequest();

        ModelState.Remove(nameof(Product.Category));
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(product.CategoryId);
            return View(product);
        }

        await products.UpdateAsync(product);
        TempData["Success"] = $"Product '{product.Name}' was updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var product = await products.GetWithCategoryAsync(id.Value);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await products.GetByIdAsync(id);
        if (product is null) return NotFound();

        await products.DeleteAsync(id);
        TempData["Success"] = $"Product '{product.Name}' was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selected = null)
        => ViewBag.Categories = new SelectList(await categories.GetAllAsync(), "Id", "Name", selected);
}
