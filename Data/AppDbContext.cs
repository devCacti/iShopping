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

            // SQL Server does not allow multiple cascade paths to the same table.
            // Since Budget, ShoppingList, etc. have more than one FK pointing to Users
            // (e.g. CreatedBy and UpdatedBy), EF Core's default CASCADE delete would
            // create ambiguous delete paths. This cannot be configured via data annotations
            // so we use the Fluent API here to set NoAction on the secondary FKs.

            // Budget
            modelBuilder.Entity<Budget>()
                .HasOne(b => b.UpdatedBy)
                .WithMany()
                .HasForeignKey(b => b.UpdatedById)
                .OnDelete(DeleteBehavior.NoAction);

            // ShoppingList
            modelBuilder.Entity<ShoppingList>()
                .HasOne(s => s.UpdatedBy)
                .WithMany()
                .HasForeignKey(s => s.UpdatedById)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ShoppingList>()
                .HasOne(s => s.ClosedBy)
                .WithMany()
                .HasForeignKey(s => s.ClosedById)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}