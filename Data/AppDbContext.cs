using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Data
{
    internal class AppDbContext : DbContext
    {
        public AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Budget> Budgets { get; set; }

        public DbSet<Purchase> Purchases { get; set; }

        public DbSet<ItemType> ItemTypes { get; set; }

        public DbSet<Item> Items { get; set; }

        public DbSet<PlannedItem> PlannedItems { get; set; }

        public DbSet<UnplannedItem> UnplannedItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.\\SQLEXPRESS;Database=iShopping;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // BUDGET
            // =========================
            modelBuilder.Entity<Budget>()
                .HasOne(b => b.CreatedBy)
                .WithMany(u => u.CreatedBudgets)
                .HasForeignKey(b => b.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Budget>()
                .HasOne(b => b.UpdatedBy)
                .WithMany(u => u.UpdatedBudgets)
                .HasForeignKey(b => b.UpdatedById)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // PURCHASE
            // =========================
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.CreatedBy)
                .WithMany(u => u.CreatedPurchases)
                .HasForeignKey(p => p.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.ClosedBy)
                .WithMany(u => u.ClosedPurchases)
                .HasForeignKey(p => p.ClosedById)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // PLANNED ITEM
            // =========================
            modelBuilder.Entity<PlannedItem>()
                .HasOne(p => p.CreatedBy)
                .WithMany(u => u.CreatedPlannedItems)
                .HasForeignKey(p => p.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PlannedItem>()
                .HasOne(p => p.UpdatedBy)
                .WithMany(u => u.UpdatedPlannedItems)
                .HasForeignKey(p => p.UpdatedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
