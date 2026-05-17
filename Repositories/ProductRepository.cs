using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SmartGearOnline.Data;
using SmartGearOnline.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartGearOnline.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly SmartGearOnlineContext _context;
        private readonly IMemoryCache _cache;

        public ProductRepository(SmartGearOnlineContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            if (!_cache.TryGetValue("ProductList", out IEnumerable<Product> products))
            {
                products = await _context.Products.ToListAsync();
                _cache.Set("ProductList", products, TimeSpan.FromMinutes(5));
            }
            return products;
        }

        public async Task<Product?> GetByIdAsync(int id) =>
            await _context.Products.FindAsync(id);

        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            _cache.Remove("ProductList");
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            _cache.Remove("ProductList");
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                _cache.Remove("ProductList");
            }
        }
    }


}

