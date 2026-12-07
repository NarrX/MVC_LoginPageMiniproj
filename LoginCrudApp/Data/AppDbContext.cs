using System.Text.Json;
using LoginCrudApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace LoginCrudApp.Data;

public class AppDbContext : DbContext
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        IHttpContextAccessor? httpContextAccessor = null)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<Account> Accounts { get; set; }
    public DbSet<AccountSummaryView> AccountSummaries { get; set; }

    public DbSet<AccountInfo> AccountInfos => Set<AccountInfo>();
    public DbSet<AccountInfoView> AccountInfoViews => Set<AccountInfoView>();
    
    public DbSet<AuditTrail> AuditTrails => Set<AuditTrail>();
    public DbSet<DailyEntry> DailyEntries => Set<DailyEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AccountSummaryView>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_AccountSummaries", "dbo");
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

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var auditEntries = await CreateAuditEntriesAsync(cancellationToken);
        var result = await base.SaveChangesAsync(cancellationToken);

        if (auditEntries.Count > 0)
        {
            foreach (var pending in auditEntries)
            {
                if (pending.Entry.State is EntityState.Unchanged or EntityState.Added)
                {
                    var idProp = pending.Entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                    var recordId = ParseIntId(idProp?.CurrentValue);
                    if (recordId > 0)
                    {
                        pending.Trail.AffectedTableId = recordId;
                    }
                }
            }

            AuditTrails.AddRange(auditEntries.Select(x => x.Trail));
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    private async Task<(int UserId, string UserName)> GetCurrentActorAsync(CancellationToken cancellationToken)
    {
        var sessionUser = _httpContextAccessor?.HttpContext?.Session.GetString("LoggedInUser");
        var sessionIdText = _httpContextAccessor?.HttpContext?.Session.GetString("LoggedInUserId");
        int.TryParse(sessionIdText, out var sessionId);

        if (!string.IsNullOrWhiteSpace(sessionUser))
        {
            if (sessionId <= 0)
            {
                var matchedId = await Accounts
                    .AsNoTracking()
                    .Where(a => a.Username == sessionUser)
                    .Select(a => (int?)a.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                sessionId = matchedId ?? 0;
            }

            return (sessionId, sessionUser);
        }

        var authName = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
        if (!string.IsNullOrWhiteSpace(authName))
        {
            return (sessionId, authName);
        }

        return (0, "System");
    }

    private static int ParseIntId(object? value)
    {
        if (value == null) return 0;
        if (value is int intVal) return intVal;
        return int.TryParse(value.ToString(), out var parsed) ? parsed : 0;
    }

    private async Task<List<(EntityEntry Entry, AuditTrail Trail)>> CreateAuditEntriesAsync(
        CancellationToken cancellationToken)
    {
        ChangeTracker.DetectChanges();

        var (actorId, actorName) = await GetCurrentActorAsync(cancellationToken);
        var now = DateTime.Now;
        var entries = new List<(EntityEntry, AuditTrail)>();

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditTrail ||
                entry.State is EntityState.Detached or EntityState.Unchanged)
            {
                continue;
            }

            var changedValues = new Dictionary<string, object?>();

            foreach (var prop in entry.Properties)
            {
                if (prop.Metadata.IsPrimaryKey()) continue;

                if (string.Equals(prop.Metadata.Name, "Password", StringComparison.OrdinalIgnoreCase))
                {
                    changedValues[prop.Metadata.Name] = "***";
                    continue;
                }

                if (entry.State == EntityState.Added)
                {
                    changedValues[prop.Metadata.Name] = prop.CurrentValue;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    changedValues[prop.Metadata.Name] = prop.OriginalValue;
                }
                else if (entry.State == EntityState.Modified && prop.IsModified)
                {
                    changedValues[prop.Metadata.Name] = new
                    {
                        Old = prop.OriginalValue,
                        New = prop.CurrentValue
                    };
                }
            }

            var pkProp = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
            var tableName = entry.Metadata.GetTableName() ?? entry.Metadata.ClrType.Name;

            var trail = new AuditTrail
            {
                AffectedTable = tableName,
                AffectedTableId = ParseIntId(pkProp?.CurrentValue ?? pkProp?.OriginalValue),
                performedById = actorId,
                performedByName = actorName,
                Action = entry.State.ToString(),
                Changes = changedValues.Count > 0 ? JsonSerializer.Serialize(changedValues) : null,
                Timestamp = now
            };

            entries.Add((entry, trail));
        }

        return entries;
    }
}