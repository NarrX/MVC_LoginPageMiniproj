using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginCrudApp.Data;

namespace LoginCrudApp.Controllers

{
    public class ViewLoginController : Controller
    {
        private readonly AppDbContext _context;

        public ViewLoginController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userName = HttpContext.Session.GetString("LoggedInUser");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Index", "Account");
            }

            ViewBag.LoggedInUser = userName;

            var summaries = await _context.AccountSummaries.AsNoTracking().OrderBy(s => s.Id).ToListAsync();
            return View(summaries);
        }

    }

}