namespace StoreOrderBackEnd.Models
{
    public class Receipts
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public VendorType Vendor { get; set; } // Using your Enum from earlier!
        public required List<ProductOrdered> Items { get; set; }
    }
}
