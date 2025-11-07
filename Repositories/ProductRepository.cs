using Microsoft.EntityFrameworkCore;
using ProductManagementApi.Data;
using ProductManagementApi.Models;
using ProductManagement.Repositories.Interfaces;

namespace ProductManagementApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _ctx;

        public ProductRepository(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task AddAsync(Product product)
        {
            await _ctx.Products.AddAsync(product);
        }

        public void Delete(Product product)
        {
            _ctx.Products.Remove(product);
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _ctx.Products.AsNoTracking().ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _ctx.Products.FindAsync(id);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _ctx.SaveChangesAsync();
        }

        public void Update(Product product)
        {
            _ctx.Products.Update(product);
        }
    }
}
