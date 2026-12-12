using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.DAL.Models;
using EcommerceMvc.DAL.Repositories.Interfaces;

namespace EcommerceMvc.BLL.Services;

public class CategoryService(IUnitOfWork uow) : ICategoryService
{
    public async Task<IReadOnlyList<Category>> GetAllAsync() => await uow.Categories.GetAllAsync();

    public async Task<Category?> GetByIdAsync(int id) => await uow.Categories.GetByIdAsync(id);

    public async Task<Category?> GetWithProductsAsync(int id) => await uow.Categories.GetWithProductsAsync(id);

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        => await uow.Categories.NameExistsAsync(name, excludeId);

    public async Task CreateAsync(Category category)
    {
        await uow.Categories.AddAsync(category);
        await uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        uow.Categories.Update(category);
        await uow.SaveChangesAsync();
    }

    public async Task<bool> TryDeleteAsync(int id)
    {
        if (await uow.Categories.HasProductsAsync(id)) return false;

        var category = await uow.Categories.GetByIdAsync(id);
        if (category is null) return true; // already gone

        uow.Categories.Remove(category);
        await uow.SaveChangesAsync();
        return true;
    }
}
