using Inventory.Core.Model;
using Inventory.Core.ViewModels;

namespace AspDotNetWebApp.Repository.Interface
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);      

    }
}
