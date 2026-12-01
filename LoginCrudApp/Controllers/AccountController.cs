using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginCrudApp.Data;
using LoginCrudApp.Models;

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

        // CREATE: Save form submission to SQLite
        [HttpPost]
        public async Task<IActionResult> Create(Account user)
        {
            if (ModelState.IsValid)
            {
                _context.Accounts.Add(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: Load edit form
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
                return RedirectToAction(nameof(Index));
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
            return RedirectToAction(nameof(Index));
        }
    }
}