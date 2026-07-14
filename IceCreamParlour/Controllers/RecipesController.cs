using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IceCreamParlour.Data;
using IceCreamParlour.Models;

namespace IceCreamParlour.Controllers
{
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public RecipesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Free()
        {
            var recipes = new List<FreeRecipe>
            {
                new FreeRecipe { Title = "Classic Vanilla Bean",     Description = "A silky vanilla base made with real vanilla pods and fresh cream.", ColorClass = "flavor-vanilla",    PrepTime = "20 min", Difficulty = "Easy" },
                new FreeRecipe { Title = "Fudgy Double Chocolate",   Description = "Rich cocoa ice-cream loaded with dark chocolate chunks.",           ColorClass = "flavor-chocolate",  PrepTime = "25 min", Difficulty = "Easy" },
                new FreeRecipe { Title = "Fresh Strawberry Swirl",   Description = "Sweet strawberry puree swirled through a creamy base.",             ColorClass = "flavor-strawberry", PrepTime = "30 min", Difficulty = "Medium" },
                new FreeRecipe { Title = "Tropical Mango Sorbet",    Description = "A dairy-free sorbet bursting with ripe mango flavor.",               ColorClass = "flavor-mango",      PrepTime = "15 min", Difficulty = "Easy" },
                new FreeRecipe { Title = "Roasted Pistachio Cream",  Description = "Toasted pistachios blended into a nutty, pale-green ice-cream.",     ColorClass = "flavor-pistachio",  PrepTime = "35 min", Difficulty = "Medium" },
                new FreeRecipe { Title = "Cookie Dough Crunch",      Description = "Vanilla ice-cream packed with chunks of edible cookie dough.",       ColorClass = "flavor-choco-chip", PrepTime = "30 min", Difficulty = "Medium" },
            };

            // Blend in community recipes that admins have approved.
            var approved = await _db.SubmittedRecipes
                .Where(r => r.Status == RecipeStatus.Approved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var palette = new[] { "flavor-vanilla", "flavor-chocolate", "flavor-strawberry", "flavor-mango", "flavor-pistachio", "flavor-choco-chip" };
            for (int i = 0; i < approved.Count; i++)
            {
                var r = approved[i];
                recipes.Add(new FreeRecipe
                {
                    Title = r.Title,
                    Description = r.Category,
                    ColorClass = palette[i % palette.Length],
                    PrepTime = $"{r.PrepTimeMinutes} min",
                    Difficulty = "Community"
                });
            }

            return View(recipes);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new RecipeFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RecipeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var submittedBy = User.Identity?.IsAuthenticated == true ? User.FindFirstValue(ClaimTypes.Name) ?? "" : "";
            var submittedByEmail = User.Identity?.IsAuthenticated == true ? User.FindFirstValue(ClaimTypes.Email) ?? "" : "";

            _db.SubmittedRecipes.Add(new SubmittedRecipe
            {
                Title = model.Title,
                Category = model.Category,
                Ingredients = model.Ingredients,
                Steps = model.Steps,
                PrepTimeMinutes = model.PrepTimeMinutes,
                SubmittedByName = submittedBy,
                SubmittedByEmail = submittedByEmail,
                Status = RecipeStatus.Pending,
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            ViewBag.Success = true;
            return View(new RecipeFormViewModel());
        }
    }
}
