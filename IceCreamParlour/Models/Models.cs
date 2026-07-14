namespace IceCreamParlour.Models
{
    public class HomeViewModel
    {
        public List<Flavor> Flavors { get; set; } = new();
        public List<RecipeBook> RecipeBooks { get; set; } = new();
        public List<TopRecipe> TopRecipes { get; set; } = new();
    }

    public class Flavor
    {
        public string Name { get; set; } = string.Empty;
        public string ColorClass { get; set; } = string.Empty;
        public bool Locked { get; set; } = true;
    }

    public class RecipeBook
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ColorClass { get; set; } = string.Empty;
    }

    public class TopRecipe
    {
        public int Rank { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalAdmins { get; set; }
        public int PendingRecipes { get; set; }
        public int ApprovedRecipes { get; set; }
        public int UnreadMessages { get; set; }
        public int TotalFeedback { get; set; }
        public int TotalOrders { get; set; }
        public List<BookOrder> RecentOrders { get; set; } = new();
        public List<ContactMessage> RecentMessages { get; set; } = new();
    }

    public class LoginViewModel
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Password)]
        [System.ComponentModel.DataAnnotations.MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class FaqFormViewModel
    {
        public int Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MaxLength(250)]
        public string Question { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Answer { get; set; } = string.Empty;

        public int SortOrder { get; set; } = 0;
    }

    public class ContactViewModel
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string FullName { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Message { get; set; } = string.Empty;
    }

    public class FeedbackViewModel
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string FullName { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Range(1, 5)]
        public int Rating { get; set; } = 5;

        [System.ComponentModel.DataAnnotations.Required]
        public string Comments { get; set; } = string.Empty;
    }

    public class RecipeFormViewModel
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string Title { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Category { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Ingredients { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Steps { get; set; } = string.Empty;

        public int PrepTimeMinutes { get; set; } = 15;
    }

    public class FreeRecipe
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ColorClass { get; set; } = string.Empty;
        public string PrepTime { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
    }

    public class FaqItem
    {
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
    }
}
