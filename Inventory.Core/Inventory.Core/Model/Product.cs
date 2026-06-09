using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Core.Model
{
    public class Product
    {
        public int ProductId { get; set; }
        public string SKU { get; set; } = null!;
        public string Name { get; set; } = null!;
        public decimal SellingPrice { get; set; }
        public decimal GSTPercent { get; set; }
        public int ReorderLevel { get; set; }

        public ICollection<StockTransaction>? StockTransactions { get; set; }
    }
}
