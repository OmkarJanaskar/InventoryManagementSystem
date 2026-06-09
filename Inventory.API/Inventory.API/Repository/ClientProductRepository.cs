using Inventory.API.Data;
using Inventory.Core.Repository.Interface;
using Inventory.Core.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Repository
{
    public class ClientProductRepository: IClientProductRepository
    {
        private readonly InventoryDBContext _inventoryDBContext;

        public ClientProductRepository(InventoryDBContext inventoryDBContext)
        {
            _inventoryDBContext = inventoryDBContext;
        }

        public async Task<List<ClientProductVM>> GetProductAsync()
        {
            return await _inventoryDBContext.Products
                .Select(p => new ClientProductVM
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    SellingPrice = p.SellingPrice,
                    GSTPercent = p.GSTPercent
                })
                .ToListAsync();
        }

    }
}
