// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using ProductApi.Entities;

namespace ProductApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // We don't need DbSet because we're using only Stored Procedures
        // But keep it for potential future use
        public DbSet<Product> Products => Set<Product>();
    }
}