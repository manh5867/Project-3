using Microsoft.AspNetCore.Identity;
using IceCreamParlour.Models;

namespace IceCreamParlour.Data
{
    /// <summary>
    /// Creates the SQLite database (if missing) and seeds the initial admin
    /// account plus starter FAQ content the first time the app runs.
    /// </summary>
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext db, IConfiguration configuration)
        {
            db.Database.EnsureCreated();

            var hasher = new PasswordHasher<User>();

            if (!db.Users.Any(u => u.Role == UserRoles.Admin))
            {
                var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@icecreamparlour.com";
                var adminPassword = configuration["SeedAdmin:Password"] ?? "Admin@12345";
                var adminName = configuration["SeedAdmin:FullName"] ?? "Site Administrator";

                var admin = new User
                {
                    FullName = adminName,
                    Email = adminEmail.Trim().ToLowerInvariant(),
                    Role = UserRoles.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                admin.PasswordHash = hasher.HashPassword(admin, adminPassword);

                db.Users.Add(admin);
                db.SaveChanges();
            }

            if (!db.FaqEntries.Any())
            {
                db.FaqEntries.AddRange(
                    new FaqEntry { Question = "Do I need an account to view recipes?", Answer = "Free recipes are open to everyone. Our full flavor library and exclusive recipes unlock once you register for a free membership.", SortOrder = 1 },
                    new FaqEntry { Question = "How do I order a recipe book?", Answer = "Open the 'Order Books' page, choose the book you want and the quantity, then complete checkout. A confirmation email is sent right after payment.", SortOrder = 2 },
                    new FaqEntry { Question = "Can I submit my own recipe?", Answer = "Yes! Head to 'Adding Recipe', fill in the ingredients and steps, and submit. Our team reviews every submission before it goes live.", SortOrder = 3 },
                    new FaqEntry { Question = "What payment methods are accepted?", Answer = "We accept all major credit and debit cards along with popular digital wallets. All payments are processed securely.", SortOrder = 4 },
                    new FaqEntry { Question = "How long does delivery take for physical recipe books?", Answer = "Standard delivery takes 3-5 business days. Expedited shipping options are available at checkout.", SortOrder = 5 },
                    new FaqEntry { Question = "How can I contact customer support?", Answer = "Use the 'Contact Us' page or call our Customer Care line at +1 234 567 890. Our team is available 24/7.", SortOrder = 6 }
                );
                db.SaveChanges();
            }
        }
    }
}
