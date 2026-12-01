using Microsoft.EntityFrameworkCore;
using LoginCrudApp,Models;

namespace LoginCrudApp.Data

{
    public class AppDbContext : AppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Account> Accounts {get; set; }
    }
}