using System.ComponentModel.DataAnnotations.Schema;

namespace StoreOrderBackEnd.Models
{
    public class ProductOrdered
    {
        public int Id { get; set; }
        public int CaseCount { get; set; }
        public Products? Product { get; set; }
        [ForeignKey("Product")]
        public required int ProductId { get; set; }
        public DateTime? Date { get; set; }
    }
}
