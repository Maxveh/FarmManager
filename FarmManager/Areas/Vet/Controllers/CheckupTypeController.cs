using FarmManager.Data;
using FarmManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.Vet.Controllers
{
    [Area("Vet")]

    public class CheckupTypeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckupTypeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.CheckupTypes.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Cost")] CheckupType checkupType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(checkupType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(checkupType);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var checkupType = await _context.CheckupTypes.FindAsync(id);
            if (checkupType == null)
            {
                return NotFound();
            }
            return View(checkupType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Cost")] CheckupType checkupType)
        {
            if (id != checkupType.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(checkupType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CheckupTypeExists(checkupType.Id))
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
            return View(checkupType);
        }

        private bool CheckupTypeExists(int id)
        {
            return _context.CheckupTypes.Any(e => e.Id == id);
        }
    }
}
