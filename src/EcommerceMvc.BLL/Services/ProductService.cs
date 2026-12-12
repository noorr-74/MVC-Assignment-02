using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.DAL.Models;
using EcommerceMvc.DAL.Repositories.Interfaces;

namespace EcommerceMvc.BLL.Services;

public class ProductService(IUnitOfWork uow) : IProductService
{
    public async Task<IReadOnlyList<Product>> GetAllAsync() => await uow.Products.GetAllWithCategoryAsync();

    public async Task<Product?> GetByIdAsync(int id) => await uow.Products.GetByIdAsync(id);

    public async Task<Product?> GetWithCategoryAsync(int id) => await uow.Products.GetWithCategoryAsync(id);

    public async Task CreateAsync(Product product)
    {
        await uow.Products.AddAsync(product);
        await uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        uow.Products.Update(product);
        await uow.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await uow.Products.GetByIdAsync(id);
        if (product is null) return false;

        uow.Products.Remove(product);
        await uow.SaveChangesAsync();
        return true;
    }
}
