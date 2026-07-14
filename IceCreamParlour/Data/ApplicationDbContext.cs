using Microsoft.EntityFrameworkCore;
using IceCreamParlour.Models;

namespace IceCreamParlour.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<SubmittedRecipe> SubmittedRecipes => Set<SubmittedRecipe>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<FeedbackEntry> FeedbackEntries => Set<FeedbackEntry>();
        public DbSet<BookOrder> BookOrders => Set<BookOrder>();
        public DbSet<FaqEntry> FaqEntries => Set<FaqEntry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
