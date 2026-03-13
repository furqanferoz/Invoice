using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Invoice.Domain.Entities;

namespace Invoice.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<InvoiceEntity> Invoices { get; set; } = null!;
        public DbSet<Quotation> Quotations { get; set; } = null!;
        public DbSet<DeliveryChallan> DeliveryChallans { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Apply configurations if needed
            modelBuilder.Entity<InvoiceEntity>()
                .Property(i => i.TotalAmount)
                .HasColumnType("decimal(18,2)");
                
            modelBuilder.Entity<Quotation>()
                .Property(q => q.TotalAmount)
                .HasColumnType("decimal(18,2)");
                
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}
