using Firmeza.Domain.Entities;
using Firmeza.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleDetail> SaleDetails => Set<SaleDetail>();
    public DbSet<ImportLog> ImportLogs => Set<ImportLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Price).HasPrecision(14, 2);
            entity.HasIndex(p => p.Name);
            entity.HasIndex(p => p.Category);
        });

        builder.Entity<Customer>(entity =>
        {
            entity.HasIndex(c => c.Document).IsUnique();
            entity.HasIndex(c => c.Email);
        });

        builder.Entity<Sale>(entity =>
        {
            entity.Property(s => s.Subtotal).HasPrecision(14, 2);
            entity.Property(s => s.Tax).HasPrecision(14, 2);
            entity.Property(s => s.Total).HasPrecision(14, 2);
            entity.HasIndex(s => s.Number).IsUnique();
            entity.HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<SaleDetail>(entity =>
        {
            entity.Property(d => d.UnitPrice).HasPrecision(14, 2);
            entity.Property(d => d.LineTotal).HasPrecision(14, 2);
            entity.HasOne(d => d.Sale)
                .WithMany(s => s.Details)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(d => d.Product)
                .WithMany(p => p.SaleDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
