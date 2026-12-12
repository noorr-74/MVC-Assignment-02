using EcommerceMvc.DAL.Data;
using EcommerceMvc.DAL.Models;
using EcommerceMvc.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMvc.DAL.Repositories.Implementations;

public class ProductRepository(AppDbContext context) : GenericRepository<Product>(context), IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllWithCategoryAsync()
        => await Set.AsNoTracking().Include(p => p.Category).OrderBy(p => p.Name).ToListAsync();

    public async Task<Product?> GetWithCategoryAsync(int id)
        => await Set.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
}
