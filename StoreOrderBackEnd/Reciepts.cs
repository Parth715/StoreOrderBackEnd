namespace StoreOrderBackEnd
{
    public class Reciepts
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public VendorType Vendor { get; set; } // Using your Enum from earlier!
        public List<Product> Items { get; set; }
    }
}
