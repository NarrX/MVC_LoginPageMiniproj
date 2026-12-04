using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginCrudApp.Data;
using LoginCrudApp.Models;

namespace LoginCrudApp.Controllers
{
    public class AccountInfoController : Controller
    {
        private readonly AppDbContext _context;

        public AccountInfoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await _context.AccountInfoViews
                .AsNoTracking()
                .OrderBy(i => i.Id)
                .ToListAsync();

            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AccountInfo());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AccountInfo model)
        {
            ModelState.Remove(nameof(AccountInfo.AccountObj));

            var accountExists = await _context.Accounts
                .AsNoTracking()
                .AnyAsync(a => a.Id == model.AccountId);

            if (!accountExists)
            {
                ModelState.AddModelError(nameof(AccountInfo.AccountId), "Referenced Account ID does not exist.");
            }

            if (!ModelState.IsValid)
            {
                TempData["CrudStatus"] = "error";
                TempData["CrudMessage"] = "Please check the input fields and valid Account ID.";
                return View(model);
            }

            _context.AccountInfos.Add(model);
            await _context.SaveChangesAsync();

            TempData["CrudStatus"] = "success";
            TempData["CrudMessage"] = "Account info created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.AccountInfos
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AccountInfo model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            ModelState.Remove(nameof(AccountInfo.AccountObj));

            var accountExists = await _context.Accounts
                .AsNoTracking()
                .AnyAsync(a => a.Id == model.AccountId);

            if (!accountExists)
            {
                ModelState.AddModelError(nameof(AccountInfo.AccountId), "Referenced Account ID does not exist.");
            }

            if (!ModelState.IsValid)
            {
                TempData["CrudStatus"] = "error";
                TempData["CrudMessage"] = "Please check the input fields and valid Account ID.";
                return View(model);
            }

            var existing = await _context.AccountInfos.FirstOrDefaultAsync(i => i.Id == id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.AccountId = model.AccountId;
            existing.EntryName = model.EntryName;
            existing.Address = model.Address;
            existing.PhoneNum = model.PhoneNum;

            await _context.SaveChangesAsync();

            TempData["CrudStatus"] = "success";
            TempData["CrudMessage"] = "Account info updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.AccountInfos.FirstOrDefaultAsync(i => i.Id == id);
            if (item == null)
            {
                TempData["CrudStatus"] = "error";
                TempData["CrudMessage"] = "Account info record was not found.";
                return RedirectToAction(nameof(Index));
            }

            _context.AccountInfos.Remove(item);
            await _context.SaveChangesAsync();

            TempData["CrudStatus"] = "success";
            TempData["CrudMessage"] = "Account info deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}