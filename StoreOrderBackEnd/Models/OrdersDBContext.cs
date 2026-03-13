using Microsoft.EntityFrameworkCore;

namespace StoreOrderBackEnd.Models
{
    public class OrdersDBContext : DbContext
    {
        public OrdersDBContext(DbContextOptions<OrdersDBContext> options) : base(options) { }
        public DbSet<Receipts> Receipts { get; set; }
        public DbSet<ProductOrdered> ProductsOrdered { get; set; }
        public DbSet<Products> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Configure Product entity and relationship: one Receipt has many Products
            builder.Entity<ProductOrdered>(e =>
            {
                e.ToTable("ProductsOrdered");
                e.HasKey(p => p.Id);
                e.Property(p => p.CaseCount);
                // Each ProductOrdered references a single Product; a Product can have many ProductOrdered entries
                e.HasOne(p => p.Product)
                 .WithMany()
                 .HasForeignKey(p => p.ProductId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Receipts entity and one-to-many relationship with Products
            builder.Entity<Receipts>(r =>
            {
                r.ToTable("Receipts");
                r.HasKey(x => x.Id);
                r.Property(x => x.Date);
                r.Property(x => x.Vendor);
                r.HasMany(x => x.Items);
            });

            // Configure the Products entity
            builder.Entity<Products>(p =>
            {
                p.ToTable("Products");
                p.HasKey(x => x.Id);
                p.Property(x => x.Name);
                p.Property(x => x.Vendor);
                p.Property(x => x.Size);
                p.Property(x => x.filepath);
            });
        }
    }
}
