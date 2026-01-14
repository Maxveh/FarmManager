using FarmManager.Data;
using FarmManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.FarmManager.Controllers
{
    [Area("FarmManager")]

    public class ChickenGroupController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChickenGroupController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.ChickenGroups.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Type,Quantity,AgeInWeeks")] ChickenGroup chickenGroup)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chickenGroup);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(chickenGroup);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chickenGroup = await _context.ChickenGroups.FindAsync(id);
            if (chickenGroup == null)
            {
                return NotFound();
            }
            return View(chickenGroup);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Type,Quantity,AgeInWeeks")] ChickenGroup chickenGroup)
        {
            if (id != chickenGroup.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chickenGroup);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChickenGroupExists(chickenGroup.Id))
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
            return View(chickenGroup);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chickenGroup = await _context.ChickenGroups
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chickenGroup == null)
            {
                return NotFound();
            }

            return View(chickenGroup);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chickenGroup = await _context.ChickenGroups.FindAsync(id);
            _context.ChickenGroups.Remove(chickenGroup);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChickenGroupExists(int id)
        {
            return _context.ChickenGroups.Any(e => e.Id == id);
        }
    }
}
