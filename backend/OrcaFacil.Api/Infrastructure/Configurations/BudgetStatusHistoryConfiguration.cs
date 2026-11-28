using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrcaFacil.Api.Models.Entities;

namespace OrcaFacil.Infrastructure.Configurations;

public class BudgetStatusHistoryConfiguration : IEntityTypeConfiguration<BudgetStatusHistory>
{
    public void Configure(EntityTypeBuilder<BudgetStatusHistory> builder)
    {
        builder.ToTable("budget_status_history", t =>
        {
            t.HasCheckConstraint(
                "ck_history_from_status",
                "from_status IS NULL OR from_status BETWEEN 1 AND 4"
            );
            t.HasCheckConstraint(
                "ck_history_to_status",
                "to_status BETWEEN 1 AND 4"
            );
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityAlwaysColumn();
        builder.Property(x => x.ChangedAt).HasDefaultValueSql("now()");

        builder.HasOne<Budget>()
            .WithMany()
            .HasForeignKey(x => x.BudgetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.BudgetId)
            .HasDatabaseName("ix_history_budget");
    }
}
