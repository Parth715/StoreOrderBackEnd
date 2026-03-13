namespace StoreOrderBackEnd.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public VendorType Vendor { get; set; }
        public Amount Size { get; set; }
        public string filepath { get; set; }
    }

    public enum Amount
    {
        FourPack = 1,
        SixPack = 2,
        TwelvePack = 3,
        TwentyFourPack = 4,
    }
}
