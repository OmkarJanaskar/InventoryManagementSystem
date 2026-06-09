using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Core.ViewModels
{
    public class ClientProductVM
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public decimal SellingPrice { get; set; }
        public decimal GSTPercent { get; set; }
    }
}
