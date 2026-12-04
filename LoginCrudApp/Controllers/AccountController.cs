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
            if (!ModelState.IsValid)
            {
                TempData["CrudStatus"] = "error";
                TempData["CrudMessage"] = "Failed to create account. please check your input fields.";
                return RedirectToAction("Index", "ViewLogin");
            }
        
            try
            {
                _context.Accounts.Add(user);
                await _context.SaveChangesAsync();

                TempData["CrudStatus"] = "success";
                TempData["CrudMessage"] = "Account created successfully.";
            }
            catch (Exception)
            {
                TempData["CrudStatus"] = "error";
                TempData["CrudMessage"] = "Failed to create account due to a database error.";
            }
            return RedirectToAction("Index", "ViewLogin");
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
            if (!ModelState.IsValid)
            {
                TempData["CrudStatus"] = "error";
                TempData["CrudMessage"] = "Failed to update account. please check your input fields.";
            }

            try
            {
                _context.Update(user);
                await _context.SaveChangesAsync();

                TempData["CrudStatus"] = "success";
                TempData["CrudMessage"] = $"Account '{user.Username}' was updated successfully.";
            }
            catch (Exception)
            {
                TempData["CrudStatus"] = "error";
                TempData["CrudMessage"] = "Failed to update account due to a database error.";
            }
            return RedirectToAction("Index", "ViewLogin");
        }

        // DELETE: Remove entry
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = await _context.Accounts.FindAsync(id);
                if (user == null)
                {
                    TempData["CrudStatus"] = "error";
                    TempData["CrudMessage"] = "Delete failed: account was not found.";
                    return RedirectToAction("Index", "ViewLogin");
                }


                var deletedName = user.Username;
                _context.Accounts.Remove(user);
                await _context.SaveChangesAsync();

                TempData["CrudStatus"] = "success";
                TempData["CrudMessage"] = "Account deleted successfully.";
            
            }

            catch (Exception)
            {
                TempData["CrudStatus"] = "error";
                TempData["CrudMessage"] = "Failed to delete account due to a database error.";
            }
            return RedirectToAction("Index", "ViewLogin");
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


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadExcel(IFormFile? excelFile)
        {
            var userName = HttpContext.Session.GetString("LoggedInUser");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction(nameof(Index));
            }

            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["UploadError"] = "Please choose a non-empty .xlsx file.";
                return RedirectToAction("Index", "ViewLogin");
            }

            if (!string.Equals(Path.GetExtension(excelFile.FileName), ".xlsx"))
            {
                TempData["UploadError"] = "Invalid file format. Please upload a .xlsx file.";
                return RedirectToAction("Index", "ViewLogin");
            }


            var RowsToUpload = new List<(int Id, string Username, string Password, int StoredNum)>();

            try
            {
                using var stream = excelFile.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);

                var headerRow = worksheet.FirstRowUsed();
                var columnMap = new Dictionary<string, int>();

                if (headerRow == null)
                {
                    TempData["UploadError"] = "The Excel worksheet is empty.";
                    return RedirectToAction("Index", "ViewLogin");
                }

                foreach (var cell in headerRow.CellsUsed())
                {
                    var headerName = cell.GetString().Trim();
                    if (!string.IsNullOrEmpty(headerName) && !columnMap.ContainsKey(headerName))
                    {
                        columnMap[headerName] = cell.Address.ColumnNumber;
                    }
                }

                string[] requiredColumns = ["Id","Username", "Password", "StoredNum"];
                var missingColumns = requiredColumns.Where(col => !columnMap.ContainsKey(col)).ToList();

                if (missingColumns.Count > 0)
                {
                    TempData["UploadError"] = $"Missing required columns: {string.Join(", ", missingColumns)}";
                    return RedirectToAction("Index", "ViewLogin");
                }


                foreach (var row in worksheet.RowsUsed().Skip(1))
                {
                    var idText = row.Cell(columnMap["Id"]).GetString().Trim();
                    var username = row.Cell(columnMap["Username"]).GetString().Trim();
                    var password = row.Cell(columnMap["Password"]).GetString().Trim();
                    var storedNum_asText = row.Cell(columnMap["StoredNum"]).GetString().Trim();

                    if (!int.TryParse(idText, out int id))
                    {
                        TempData["UploadError"] = $"Invalid Id '{idText}' on row {row.RowNumber()}.";
                        return RedirectToAction("Index", "ViewLogin");
                    }

                    if (!int.TryParse(storedNum_asText, out int storedNum))
                    {
                        TempData["UploadError"] = $"Invalid StoredNum '{storedNum_asText}' on row {row.RowNumber()}.";
                        return RedirectToAction("Index", "ViewLogin");
                    }

                    RowsToUpload.Add((id, username, password, storedNum ));
                }

                if (RowsToUpload.Count <= 0)
                {
                    TempData["UploadError"] = "No valid account rows were found in the Excel file.";
                    return RedirectToAction("Index", "ViewLogin");
                }
            }

            catch (Exception)
            {
                TempData["UploadError"] = "Could not open file as a valid .xlsx workbook.";
                return RedirectToAction("Index", "ViewLogin");
            }


            //replacing table
            // await using var transaction = await _context.Database.BeginTransactionAsync();
            // try
            // {
            //     var oldAccounts = await _context.Accounts.ToListAsync();
            //     _context.Accounts.RemoveRange(oldAccounts);
            //     await _context.Accounts.AddRangeAsync(UploadedAccounts);
            //     await _context.SaveChangesAsync();
            //     await transaction.CommitAsync();

            //     TempData["UploadSuccess"] = $"Replaced accounts table with {UploadedAccounts.Count} rows";
            // }


            //updating table
            int UpdatedCount = 0;
            int NewCount = 0;

            await using var transaction = await _context.Database.BeginTransactionAsync();
            var existingAccounts = (await _context.Accounts
                    .FromSqlRaw("EXEC dbo.usp_GetAllAccounts")
                    .ToListAsync())
                .ToDictionary(a => a.Id);

            await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Accounts ON;");
            try
            {

                foreach (var item in RowsToUpload)
                {

                    if (existingAccounts.TryGetValue(item.Id, out var existing))
                    {
                        bool isUnchanged =
                            existing.Username == item.Username &&
                            existing.Password == item.Password &&
                            existing.StoredNum == item.StoredNum;

                        if (isUnchanged){ continue;}

                        existing.Username = item.Username;
                        existing.Password = item.Password;
                        existing.StoredNum = item.StoredNum;
                        UpdatedCount++;
                    }
                    else
                    {
                        var newAccount = new Account
                        {
                            Id = item.Id,
                            Username = item.Username,
                            Password = item.Password,
                            StoredNum = item.StoredNum
                        };

                        _context.Accounts.Add(newAccount);
                        existingAccounts[item.Id] = newAccount;
                        NewCount++;
                    }
                }

                await _context.SaveChangesAsync();
                await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Accounts OFF;");
                await transaction.CommitAsync();
                

                TempData["UploadSuccess"] = $"Updated {UpdatedCount} accounts, Created {NewCount} accounts";
            }

            catch (Exception)
            {
                await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Accounts OFF;");
                await transaction.RollbackAsync();
                TempData["UploadError"] = "Failed to save imported accounts; existing records were preserved.";
            }
            return RedirectToAction("Index", "ViewLogin");
        }
    }
}



