namespace SmartInventoryPOS.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string SupplierName { get; set; } = "";
    }
}