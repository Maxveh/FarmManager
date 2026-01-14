using FarmManager.Services;
using FarmManager.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FarmManager.Areas.FarmWorker.Controllers
{
    public class SearchController : Controller
    {
        private readonly SearchService _searchService;

        public SearchController(SearchService searchService)
        {
            _searchService = searchService;
        }

        public async Task<IActionResult> Index(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                return View(new SearchResultViewModel());
            }

            var results = await _searchService.Search(query);
            return View(results);
        }
    }
}
