using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Budget> Budgets { get; set; }

        public DbSet<ShoppingList> ShoppingLists { get; set; }

        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<PlannedItem> PlannedItems { get; set; }
        public DbSet<UnplannedItem> UnplannedItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Requer uma instância do SQL Server Express instalada localmente, tem de ter o nome "SQLEXPRESS"
            // SQL Server Express Standard
            options.UseSqlServer("Server=.\\SQLEXPRESS;Database=iShopping;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
