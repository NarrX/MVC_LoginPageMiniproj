using Microsoft.EntityFrameworkCore;
using LoginCrudApp.Models;

namespace LoginCrudApp.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Account> Accounts {get; set; }
    }
}