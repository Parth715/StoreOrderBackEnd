namespace StoreOrderBackEnd
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CaseCount { get; set; }
        public VendorType VendorType { get; set; }
    }
}
