using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginCrudApp.Data;

namespace LoginCrudApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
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

            var accounts = await _context.Accounts.ToListAsync();
            return View(accounts);
        }

        [HttpGet]
        public async Task<IActionResult> To_ViewLogin()
        {
            var userName = HttpContext.Session.GetString("LoggedInUser");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Index", "Account");
            }

            ViewBag.LoggedInUser = userName;

            var accounts = await _context.Accounts.ToListAsync();
            return RedirectToAction("Index","ViewLogin");

        }


        [HttpGet]
        public async Task<IActionResult> To_AccountInfo()
        {
            var userName = HttpContext.Session.GetString("LoggedInUser");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Index", "Account");
            }

            ViewBag.LoggedInUser = userName;

            var accounts = await _context.Accounts.ToListAsync();
            return RedirectToAction("Index","AccountInfo");

        }


        [HttpGet]
        public async Task<IActionResult> To_AuditTrail()
        {
            var userName = HttpContext.Session.GetString("LoggedInUser");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Index", "Account");
            }

            ViewBag.LoggedInUser = userName;

            var accounts = await _context.Accounts.ToListAsync();
            return RedirectToAction("Index","AuditTrail");

        }

        [HttpGet]
        public async Task<IActionResult> To_DailyEntry()
        {
            var userName = HttpContext.Session.GetString("LoggedInUser");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Index", "Account");
            }

            ViewBag.LoggedInUser = userName;

            var accounts = await _context.Accounts.ToListAsync();
            return RedirectToAction("Index","DailyEntry");

        }


    }
}