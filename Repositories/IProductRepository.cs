using SmartGearOnline.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartGearOnline.Repositories
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
