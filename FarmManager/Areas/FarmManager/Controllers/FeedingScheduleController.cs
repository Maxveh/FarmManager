using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.FarmManager.Controllers
{
    [Area("FarmManager")]

    public class FeedingScheduleController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FeedingScheduleController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var schedules = await _context.FeedingSchedules
                .Include(fs => fs.ChickenGroup)
                .Include(fs => fs.Feed)
                .ToListAsync();
            return View(schedules);
        }

        public IActionResult Create()
        {
            ViewBag.ChickenGroups = new SelectList(_context.ChickenGroups, "Id", "Name");
            ViewBag.Feeds = new SelectList(_context.Feeds, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChickenGroupId,FeedId,Frequency,Unit")] FeedingSchedule feedingSchedule)
        {
            if (ModelState.IsValid)
            {
                var chickenGroup = await _context.ChickenGroups.FindAsync(feedingSchedule.ChickenGroupId);
                var feed = await _context.Feeds.FindAsync(feedingSchedule.FeedId);

                // Calculate feed quantity based on chicken age and count
                feedingSchedule.QuantityPerFeeding = CalculateFeedQuantity(chickenGroup, feed);

                _context.Add(feedingSchedule);
                await _context.SaveChangesAsync();

                // Generate feeding tasks based on the schedule
                await GenerateFeedingTasks(feedingSchedule);

                return RedirectToAction(nameof(Index));
            }
            ViewBag.ChickenGroups = new SelectList(_context.ChickenGroups, "Id", "Name", feedingSchedule.ChickenGroupId);
            ViewBag.Feeds = new SelectList(_context.Feeds, "Id", "Name", feedingSchedule.FeedId);
            return View(feedingSchedule);
        }

        private decimal CalculateFeedQuantity(ChickenGroup chickenGroup, Feed feed)
        {
            // This is a simplified calculation. Adjust based on actual requirements.
            decimal baseQuantity = chickenGroup.Type switch
            {
                "Chicks" => 0.05m,
                "Layers" => 0.12m,
                "Broilers" => 0.15m,
                _ => 0.1m
            };

            return (decimal)(baseQuantity * chickenGroup.Quantity);
        }

        private async System.Threading.Tasks.Task GenerateFeedingTasks(FeedingSchedule schedule)
        {
            var allUsers = await _userManager.Users.ToListAsync();
            var farmWorkers = new List<IdentityUser>();

            foreach (var user in allUsers)
            {
                if (await _userManager.IsInRoleAsync(user, SD.Role_FarmWorker))
                {
                    farmWorkers.Add(user);
                }
            }

            var tasks = new List<FeedingTask>();
            var currentDate = DateTime.Now.Date;

            for (int i = 0; i < 7; i++) // Generate tasks for the next 7 days
            {
                if (schedule.Frequency == "Daily" ||
                    (schedule.Frequency == "Weekly" && currentDate.DayOfWeek == DayOfWeek.Monday))
                {
                    tasks.Add(new FeedingTask
                    {
                        FeedingScheduleId = schedule.Id,
                        FarmWorkerId = farmWorkers[i % farmWorkers.Count].Id,
                        ScheduledTime = currentDate.AddHours(8) // Assuming feeding time is 8 AM
                    });
                }
                currentDate = currentDate.AddDays(1);
            }

            _context.FeedingTasks.AddRange(tasks);
            await _context.SaveChangesAsync();
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedingSchedule = await _context.FeedingSchedules.FindAsync(id);
            if (feedingSchedule == null)
            {
                return NotFound();
            }
            ViewBag.ChickenGroups = new SelectList(_context.ChickenGroups, "Id", "Name", feedingSchedule.ChickenGroupId);
            ViewBag.Feeds = new SelectList(_context.Feeds, "Id", "Name", feedingSchedule.FeedId);
            return View(feedingSchedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ChickenGroupId,FeedId,Frequency,QuantityPerFeeding,Unit")] FeedingSchedule feedingSchedule)
        {
            if (id != feedingSchedule.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(feedingSchedule);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FeedingScheduleExists(feedingSchedule.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ChickenGroups = new SelectList(_context.ChickenGroups, "Id", "Name", feedingSchedule.ChickenGroupId);
            ViewBag.Feeds = new SelectList(_context.Feeds, "Id", "Name", feedingSchedule.FeedId);
            return View(feedingSchedule);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedingSchedule = await _context.FeedingSchedules
                .Include(fs => fs.ChickenGroup)
                .Include(fs => fs.Feed)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (feedingSchedule == null)
            {
                return NotFound();
            }

            return View(feedingSchedule);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var feedingSchedule = await _context.FeedingSchedules.FindAsync(id);
            _context.FeedingSchedules.Remove(feedingSchedule);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FeedingScheduleExists(int id)
        {
            return _context.FeedingSchedules.Any(e => e.Id == id);
        }
    }

   
}
