using EcommerceMvc.DAL.Models;

namespace EcommerceMvc.BLL.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetWithCategoryAsync(int id);
    Task CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
