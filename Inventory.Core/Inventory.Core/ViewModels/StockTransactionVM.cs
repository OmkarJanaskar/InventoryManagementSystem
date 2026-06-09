using Microsoft.AspNetCore.Mvc.Rendering;

namespace Inventory.Core.ViewModels
{
    public class StockTransactionVM
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string TransactionType { get; set; }

        public List<SelectListItem>? Products { get; set; }
    }
}
