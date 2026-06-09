namespace Inventory.Core.ViewModels
{
    public class ProductStockListVM
    {
        public int StockTransactionId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string SKU { get; set; } = null!;

        public decimal SellingPrice { get; set; }
        public decimal GSTPercent { get; set; }
        public int ReorderLevel { get; set; }

        public int Quantity { get; set; }
        public string TransactionType { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
