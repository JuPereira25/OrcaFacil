using Microsoft.EntityFrameworkCore;
using OrcaFacil.Api.Models.Entities;
using OrcaFacil.Models;
using OrcaFacil.Models.Entities;

namespace OrcaFacil.Infrastructure.AppDbContext;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<StoredFile> StoredFiles => Set<StoredFile>();
    public DbSet<Layout> Layouts => Set<Layout>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<BudgetItem> BudgetItems => Set<BudgetItem>();
    public DbSet<BudgetStatusHistory> BudgetStatusHistories => Set<BudgetStatusHistory>();
    public DbSet<BudgetNumberSequence> BudgetNumberSequences => Set<BudgetNumberSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
