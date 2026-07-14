using Microsoft.AspNetCore.Mvc;
using IceCreamParlour.Models;

namespace IceCreamParlour.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Flavors = new List<Flavor>
                {
                    new Flavor { Name = "Vanilla",       ColorClass = "flavor-vanilla" },
                    new Flavor { Name = "Chocolate",     ColorClass = "flavor-chocolate" },
                    new Flavor { Name = "Strawberry",    ColorClass = "flavor-strawberry" },
                    new Flavor { Name = "Mango",         ColorClass = "flavor-mango" },
                    new Flavor { Name = "Pistachio",     ColorClass = "flavor-pistachio" },
                    new Flavor { Name = "Chocolate Chip",ColorClass = "flavor-choco-chip" },
                },
                RecipeBooks = new List<RecipeBook>
                {
                    new RecipeBook { Title = "Ice-Cream Classics",  Price = 20.00m, ColorClass = "book-classics" },
                    new RecipeBook { Title = "Fruitful Flavors",    Price = 18.00m, ColorClass = "book-fruitful" },
                    new RecipeBook { Title = "Chocolate Delights",  Price = 22.00m, ColorClass = "book-chocolate" },
                    new RecipeBook { Title = "Royal Sundaes",       Price = 25.00m, ColorClass = "book-royal" },
                    new RecipeBook { Title = "Kids Special Ice-Creams", Price = 15.00m, ColorClass = "book-kids" },
                },
                TopRecipes = new List<TopRecipe>
                {
                    new TopRecipe { Rank = 1, Title = "Chocolate Truffle Delight", Author = "Neha Sharma" },
                    new TopRecipe { Rank = 2, Title = "Mango Sunshine",            Author = "Rahul Verma" },
                    new TopRecipe { Rank = 3, Title = "Nutty Caramel Crunch",      Author = "Priya Patel" },
                }
            };

            return View(model);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
