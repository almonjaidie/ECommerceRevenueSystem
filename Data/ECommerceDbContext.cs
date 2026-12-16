using ECommerceRevenueSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceRevenueSystem.Data;

public class ECommerceDbContext : DbContext
{
    public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options) : base(options)
    {
    }

    public DbSet<FactSales> FactSales => Set<FactSales>();
    public DbSet<DimDate> DimDates => Set<DimDate>();
    public DbSet<DimProduct> DimProducts => Set<DimProduct>();
    public DbSet<DimCustomer> DimCustomers => Set<DimCustomer>();
    public DbSet<DimStore> DimStores => Set<DimStore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DimDate>(entity =>
        {
            entity.ToTable("DimDate");
            entity.HasKey(e => e.DateKey);
            entity.Property(e => e.FullDate).HasColumnType("date").IsRequired();
            entity.Property(e => e.MonthName).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<DimProduct>(entity =>
        {
            entity.ToTable("DimProduct");
            entity.HasKey(e => e.ProductKey);
            entity.Property(e => e.ProductID).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ProductName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Brand).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.ProductID).IsUnique();
        });

        modelBuilder.Entity<DimCustomer>(entity =>
        {
            entity.ToTable("DimCustomer");
            entity.HasKey(e => e.CustomerKey);
            entity.Property(e => e.CustomerID).HasMaxLength(20).IsRequired();
            entity.Property(e => e.CustomerName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Location).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.CustomerID).IsUnique();
        });

        modelBuilder.Entity<DimStore>(entity =>
        {
            entity.ToTable("DimStore");
            entity.HasKey(e => e.StoreKey);
            entity.Property(e => e.StoreID).HasMaxLength(20).IsRequired();
            entity.Property(e => e.StoreName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Platform).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Location).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.StoreID).IsUnique();
        });

        modelBuilder.Entity<FactSales>(entity =>
        {
            entity.ToTable("FactSales");
            entity.HasKey(e => e.SalesKey);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalRevenue).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalCost).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Profit).HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Date)
                .WithMany(d => d.Sales)
                .HasForeignKey(e => e.DateKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(e => e.ProductKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(e => e.CustomerKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Store)
                .WithMany(s => s.Sales)
                .HasForeignKey(e => e.StoreKey)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.DateKey);
            entity.HasIndex(e => e.ProductKey);
            entity.HasIndex(e => e.CustomerKey);
            entity.HasIndex(e => e.StoreKey);
        });
    }
}
