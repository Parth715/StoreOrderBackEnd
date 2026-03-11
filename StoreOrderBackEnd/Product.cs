namespace StoreOrderBackEnd
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public VendorType Vendor {get; set;}
        public int CaseCount { get; set; }
    }
}
