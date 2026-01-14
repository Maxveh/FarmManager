using FarmManager.Data;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Services
{
    public class SearchService
    {
        private readonly ApplicationDbContext _context;

        public SearchService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ViewModels.SearchResultViewModel> Search(string query)
        {
            var events = await _context.Events
                .Where(e => e.Title.Contains(query) || e.Description.Contains(query))
                .ToListAsync();

            var users = await _context.Users
                .Where(u => u.UserName.Contains(query) || u.Email.Contains(query))
                .ToListAsync();

            return new ViewModels.SearchResultViewModel
            {
                Events = events,
                //Users = users
            };
        }
    }

}
