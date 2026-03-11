using Microsoft.EntityFrameworkCore;

namespace StoreOrderBackEnd
{
    public class OrdersDBContext : DbContext
    {
        public OrdersDBContext(DbContextOptions<OrdersDBContext> options) : base(options) { }
        public DbSet<Receipts> Receipts { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Receipts>(x =>
            {
                x.ToTable("Receipts");
                x.HasKey(x => x.Id);
                x.Property(x => x.Items);
                x.Property(x => x.Date);
                x.Property(x => x.Vendor);
            });
        }
    }
}
