using Microsoft.EntityFrameworkCore;
using MotoShop.DTO;

namespace MotoShop.DAL;

public class AppDbContext : DbContext 
{
    // Biến các entity dưới thành bảng trong SQL (CatalogItems, Invoices, InvoiceLines) Server
    public DbSet<CatalogItem> CatalogItems => Set<CatalogItem>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(@"Server=localhost\SQLEXPRESS;Database=MotoShop;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<decimal>().HavePrecision(18, 0);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatalogItem>().HasData(CatalogSeed.Items);
    }
}
