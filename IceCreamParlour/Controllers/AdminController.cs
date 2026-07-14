using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IceCreamParlour.Data;
using IceCreamParlour.Models;

namespace IceCreamParlour.Controllers
{
    [Authorize(Roles = UserRoles.Admin)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ---------- Dashboard ----------
        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                TotalUsers = await _db.Users.CountAsync(),
                TotalAdmins = await _db.Users.CountAsync(u => u.Role == UserRoles.Admin),
                PendingRecipes = await _db.SubmittedRecipes.CountAsync(r => r.Status == RecipeStatus.Pending),
                ApprovedRecipes = await _db.SubmittedRecipes.CountAsync(r => r.Status == RecipeStatus.Approved),
                UnreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead),
                TotalFeedback = await _db.FeedbackEntries.CountAsync(),
                TotalOrders = await _db.BookOrders.CountAsync(),
                RecentOrders = await _db.BookOrders.OrderByDescending(o => o.CreatedAt).Take(5).ToListAsync(),
                RecentMessages = await _db.ContactMessages.OrderByDescending(m => m.CreatedAt).Take(5).ToListAsync()
            };

            return View(model);
        }

        // ---------- Users ----------
        public async Task<IActionResult> Users()
        {
            var users = await _db.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserRole(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                user.Role = user.Role == UserRoles.Admin ? UserRoles.Customer : UserRoles.Admin;
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = $"{user.FullName} is now {(user.Role == UserRoles.Admin ? "an Admin" : "a Customer")}.";
            }
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserActive(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = $"{user.FullName} has been {(user.IsActive ? "enabled" : "disabled")}.";
            }
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                if (user.Role == UserRoles.Admin && await _db.Users.CountAsync(u => u.Role == UserRoles.Admin) <= 1)
                {
                    TempData["AdminMessage"] = "You can't delete the last remaining admin account.";
                    return RedirectToAction(nameof(Users));
                }

                _db.Users.Remove(user);
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = "User deleted.";
            }
            return RedirectToAction(nameof(Users));
        }

        // ---------- Submitted recipes ----------
        public async Task<IActionResult> Recipes()
        {
            var recipes = await _db.SubmittedRecipes.OrderByDescending(r => r.CreatedAt).ToListAsync();
            return View(recipes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetRecipeStatus(int id, string status)
        {
            var recipe = await _db.SubmittedRecipes.FindAsync(id);
            if (recipe != null && (status == RecipeStatus.Approved || status == RecipeStatus.Rejected || status == RecipeStatus.Pending))
            {
                recipe.Status = status;
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = $"\"{recipe.Title}\" marked as {status}.";
            }
            return RedirectToAction(nameof(Recipes));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRecipe(int id)
        {
            var recipe = await _db.SubmittedRecipes.FindAsync(id);
            if (recipe != null)
            {
                _db.SubmittedRecipes.Remove(recipe);
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = "Recipe submission deleted.";
            }
            return RedirectToAction(nameof(Recipes));
        }

        // ---------- Contact messages ----------
        public async Task<IActionResult> Messages()
        {
            var messages = await _db.ContactMessages.OrderByDescending(m => m.CreatedAt).ToListAsync();
            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleMessageRead(int id)
        {
            var message = await _db.ContactMessages.FindAsync(id);
            if (message != null)
            {
                message.IsRead = !message.IsRead;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Messages));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _db.ContactMessages.FindAsync(id);
            if (message != null)
            {
                _db.ContactMessages.Remove(message);
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = "Message deleted.";
            }
            return RedirectToAction(nameof(Messages));
        }

        // ---------- Feedback ----------
        public async Task<IActionResult> Feedback()
        {
            var feedback = await _db.FeedbackEntries.OrderByDescending(f => f.CreatedAt).ToListAsync();
            return View(feedback);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFeedback(int id)
        {
            var entry = await _db.FeedbackEntries.FindAsync(id);
            if (entry != null)
            {
                _db.FeedbackEntries.Remove(entry);
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = "Feedback deleted.";
            }
            return RedirectToAction(nameof(Feedback));
        }

        // ---------- Book orders ----------
        public async Task<IActionResult> Orders()
        {
            var orders = await _db.BookOrders.OrderByDescending(o => o.CreatedAt).ToListAsync();
            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetOrderStatus(int id, string status)
        {
            var order = await _db.BookOrders.FindAsync(id);
            if (order != null && !string.IsNullOrWhiteSpace(status))
            {
                order.Status = status;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Orders));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _db.BookOrders.FindAsync(id);
            if (order != null)
            {
                _db.BookOrders.Remove(order);
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = "Order deleted.";
            }
            return RedirectToAction(nameof(Orders));
        }

        // ---------- FAQ ----------
        public async Task<IActionResult> Faq()
        {
            var items = await _db.FaqEntries.OrderBy(f => f.SortOrder).ToListAsync();
            return View(items);
        }

        [HttpGet]
        public IActionResult FaqCreate()
        {
            return View("FaqForm", new FaqFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FaqCreate(FaqFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("FaqForm", model);
            }

            _db.FaqEntries.Add(new FaqEntry
            {
                Question = model.Question,
                Answer = model.Answer,
                SortOrder = model.SortOrder
            });
            await _db.SaveChangesAsync();
            TempData["AdminMessage"] = "FAQ item added.";
            return RedirectToAction(nameof(Faq));
        }

        [HttpGet]
        public async Task<IActionResult> FaqEdit(int id)
        {
            var item = await _db.FaqEntries.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            var model = new FaqFormViewModel
            {
                Id = item.Id,
                Question = item.Question,
                Answer = item.Answer,
                SortOrder = item.SortOrder
            };
            return View("FaqForm", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FaqEdit(FaqFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("FaqForm", model);
            }

            var item = await _db.FaqEntries.FindAsync(model.Id);
            if (item == null)
            {
                return NotFound();
            }

            item.Question = model.Question;
            item.Answer = model.Answer;
            item.SortOrder = model.SortOrder;
            await _db.SaveChangesAsync();
            TempData["AdminMessage"] = "FAQ item updated.";
            return RedirectToAction(nameof(Faq));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FaqDelete(int id)
        {
            var item = await _db.FaqEntries.FindAsync(id);
            if (item != null)
            {
                _db.FaqEntries.Remove(item);
                await _db.SaveChangesAsync();
                TempData["AdminMessage"] = "FAQ item deleted.";
            }
            return RedirectToAction(nameof(Faq));
        }
    }
}
