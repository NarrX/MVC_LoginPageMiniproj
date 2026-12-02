using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginCrudApp.Data;
using LoginCrudApp.Models;
using ClosedXML.Excel;

namespace LoginCrudApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // READ: Login form + saved entries
        public async Task<IActionResult> Index()
        {
            var users = await _context.Accounts.ToListAsync();
            return View(users);
        }

        //CREATE (GET): Show Create Page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (POST): Save Form submission to SQLite
        [HttpPost]
        public async Task<IActionResult> Create(Account user)
        {
            if (ModelState.IsValid)
            {
                _context.Accounts.Add(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Dashboard");
        }

        // UPDATE: Load edit form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Accounts.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // UPDATE: Save edited entry
        [HttpPost]
        public async Task<IActionResult> Edit(Account user)
        {
            if (ModelState.IsValid)
            {
                _context.Update(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Dashboard");
            }
            return View(user);
        }

        // DELETE: Remove entry
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Accounts.FindAsync(id);
            if (user != null)
            {
                _context.Accounts.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> LoginCheck(string? username, string? password)
        {
            bool isValidLogin = false;
            int? FoundNumber = null;

            if (!string.IsNullOrWhiteSpace(username) && (!string.IsNullOrWhiteSpace(password))){
                var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);

                if (account != null){
                    isValidLogin = true;
                    FoundNumber = account.StoredNum;

                    HttpContext.Session.SetString("LoggedInUser", account.Username);
                    return RedirectToAction("Index","Dashboard");
                }
            }

            ViewBag.isValidLogin = isValidLogin;

            return View("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var userName = HttpContext.Session.GetString("LoggedInUser");
            if (string.IsNullOrEmpty(userName)){
                return RedirectToAction(nameof(Index));
            }

            ViewBag.LoggedInUser = userName;

            var accounts = await _context.Accounts.ToListAsync();
            return View(accounts);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index","Account");
        }





        [HttpGet]
        public async Task<IActionResult> DownloadExcel()
        {
            var accounts = await _context.Accounts.OrderBy (a =>a.Id).ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Accounts");

            worksheet.Cell(1,1).Value = "Id";
            worksheet.Cell(1,2).Value = "Username";
            worksheet.Cell(1,3).Value = "Password";
            worksheet.Cell(1,4).Value = "StoredNum";

            var StartingRow = 2;

            foreach (var account in accounts){
                worksheet.Cell(StartingRow,1).Value = account.Id;
                worksheet.Cell(StartingRow,2).Value = account.Username;
                worksheet.Cell(StartingRow,3).Value = account.Password;
                worksheet.Cell(StartingRow,4).Value = account.StoredNum;

                StartingRow++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(stream.ToArray(),"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet","accounts.xlsx");
            


        }
    }
}



