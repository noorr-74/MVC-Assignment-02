using EcommerceMvc.DAL.Models;

namespace EcommerceMvc.BLL.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category?> GetWithProductsAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);

    /// <summary>Returns false when the category still has products (it is left untouched).</summary>
    Task<bool> TryDeleteAsync(int id);
}
