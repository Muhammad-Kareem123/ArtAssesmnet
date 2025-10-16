using DemoOne_MuhammadKareem523027.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoOne_MuhammadKareem523027.Data
{
    public class AppDb:DbContext
    {
        public AppDb(DbContextOptions<AppDb>options):base(options) { }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<LoyaltyCard> LoyaltyCards { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ArtPiece> ArtPieces { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasMany(o => o.ArtPieces).WithOne(i => i.Customer).HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Category>().HasMany(o => o.ArtPieces).WithMany(i => i.Categories).UsingEntity("CategoryPieces");
            modelBuilder.Entity<LoyaltyCard>().HasOne(t => t.Customer).WithOne(r => r.LoyaltyCard).HasForeignKey<LoyaltyCard>(o => o.CustomerId);
        }
    }
}
