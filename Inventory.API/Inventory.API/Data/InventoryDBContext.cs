using Microsoft.EntityFrameworkCore;
using Inventory.Core.Model;
using AspDotNetWebApp.Models;
namespace Inventory.API.Data
{
    public class InventoryDBContext : DbContext
    {
        public InventoryDBContext(DbContextOptions<InventoryDBContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<StockTransaction> StockTransactions { get; set; } = null!;
    }
}
