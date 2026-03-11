using Microsoft.AspNetCore.Mvc;
using CodeDebugger.Services;

namespace CodeDebugger.Controllers
{
    public class HistoryController : Controller
    {
        private readonly DbService _dbService;

        public HistoryController(DbService dbService)
        {
            _dbService = dbService;
        }

        public async Task<IActionResult> Index()
        {
            var history = await _dbService.GetAllAnalysesAsync();
            return View(history);
        }
    }
}
