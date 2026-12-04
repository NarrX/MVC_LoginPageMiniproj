using Microsoft.EntityFrameworkCore;
using LoginCrudApp.Models;

namespace LoginCrudApp.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Account> Accounts {get; set; }
        public DbSet<AccountSummaryView> AccountSummaries {get; set; }

        public DbSet<AccountInfo> AccountInfos => Set<AccountInfo>();
        public DbSet<AccountInfoView> AccountInfoViews => Set<AccountInfoView>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AccountSummaryView>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_AccountSummaries","dbo");
            });

            modelBuilder.Entity<AccountInfo>(entity =>
            {
                entity.HasOne(i => i.AccountObj).WithMany()
                .HasForeignKey(i => i.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AccountInfoView>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_AccountInfoView", "dbo");
            });
        }
    }
}