using System.ComponentModel.DataAnnotations;

namespace IceCreamParlour.Models
{
    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string Customer = "Customer";
    }

    public static class RecipeStatus
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
    }

    /// <summary>
    /// Registered site user, stored in the database with a hashed password.
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Role { get; set; } = UserRoles.Customer;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// A recipe submitted by a customer through "Adding Recipe", awaiting admin review.
    /// </summary>
    public class SubmittedRecipe
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(60)]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Ingredients { get; set; } = string.Empty;

        [Required]
        public string Steps { get; set; } = string.Empty;

        public int PrepTimeMinutes { get; set; } = 15;

        [MaxLength(150)]
        public string SubmittedByName { get; set; } = string.Empty;

        [MaxLength(256)]
        public string SubmittedByEmail { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Status { get; set; } = RecipeStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ContactMessage
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class FeedbackEntry
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; } = 5;

        [Required]
        public string Comments { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class BookOrder
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string BookTitle { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        [MaxLength(150)]
        public string? CustomerName { get; set; }

        [MaxLength(256)]
        public string? CustomerEmail { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "New";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Database-backed FAQ entry, manageable by admins from the admin panel.
    /// </summary>
    public class FaqEntry
    {
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string Question { get; set; } = string.Empty;

        [Required]
        public string Answer { get; set; } = string.Empty;

        public int SortOrder { get; set; } = 0;
    }
}
