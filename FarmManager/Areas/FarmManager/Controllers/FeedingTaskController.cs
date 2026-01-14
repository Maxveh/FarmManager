using FarmManager.Data;
using FarmManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.FarmManager.Controllers
{
    [Area("FarmManager")]

    public class FeedingTaskController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FeedingTaskController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var tasks = await _context.FeedingTasks
                .Include(ft => ft.FeedingSchedule)
                .ThenInclude(fs => fs.ChickenGroup)
                .Include(ft => ft.FeedingSchedule)
                .ThenInclude(fs => fs.Feed)
                //.Where(ft => ft.FarmWorkerId == currentUser.Id)
                .ToListAsync();
            return View(tasks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteTask(int id)
        {
            var task = await _context.FeedingTasks
                .Include(ft => ft.FeedingSchedule)
                .ThenInclude(fs => fs.Feed)
                .FirstOrDefaultAsync(ft => ft.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            task.IsCompleted = true;
            task.CompletionTime = DateTime.Now;

            // Deduct feed from inventory
            task.FeedingSchedule.Feed.QuantityAvailable -= task.FeedingSchedule.QuantityPerFeeding;

            // Check if feed quantity is below threshold
            if (task.FeedingSchedule.Feed.QuantityAvailable <= task.FeedingSchedule.Feed.AlertThreshold)
            {
                // TODO: Implement alert system (e.g., send email to farm manager)
                TempData["Alert"] = $"Feed {task.FeedingSchedule.Feed.Name} is below the alert threshold!";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DailyTasks()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var today = DateTime.Now.Date;
            var tasks = await _context.FeedingTasks
                .Include(ft => ft.FeedingSchedule)
                .ThenInclude(fs => fs.ChickenGroup)
                .Include(ft => ft.FeedingSchedule)
                .ThenInclude(fs => fs.Feed)
                .Where(ft => ft.FarmWorkerId == currentUser.Id && ft.ScheduledTime.Date == today)
                .ToListAsync();
            return View(tasks);
        }
    }
}
