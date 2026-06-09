
using Inventory.Core.Model;
using Inventory.Core.ViewModels;

namespace AspDotNetWebApp.Repository.Interface
{
    public interface IStockTransactionRepository
    {
        Task<List<Product>> GetProductListAsync();
        Task AddStockTransactionAsync(StockTransaction product);
        Task<PagedResult<ProductStockListVM>> GetStockTransactionListAsync(int pageNumber, int pageSize);
        //Task<List<ProductStockListVM>> GetStockTransactionListAsync();
    }
}
