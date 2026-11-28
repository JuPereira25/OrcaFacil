using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrcaFacil.Api.Models.Entities;
using OrcaFacil.Models.Entities;

namespace OrcaFacil.Infrastructure.Configurations;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("budgets", t =>
        {
            t.HasCheckConstraint("ck_budgets_status", "status BETWEEN 1 AND 4");
            t.HasCheckConstraint(
                "ck_budgets_discount_type",
                "discount_type IS NULL OR discount_type IN (1, 2)"
            );
            t.HasCheckConstraint(
                "ck_budgets_discount_value",
                "discount_value IS NULL OR discount_value >= 0"
            );
            t.HasCheckConstraint("ck_budgets_total", "total >= 0");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityAlwaysColumn();

        builder.Property(x => x.CompanyName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ClientName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ClientPhone).HasMaxLength(20);

        builder.Property(x => x.IssueDate)
            .HasDefaultValueSql("CURRENT_DATE");

        builder.Property(x => x.Total)
            .HasPrecision(14, 2)
            .HasDefaultValue(0);

        builder.Property(x => x.DiscountValue).HasPrecision(14, 2);
        builder.Property(x => x.Status).HasDefaultValue((short)1);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Layout>()
            .WithMany()
            .HasForeignKey(x => x.LayoutId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.UserId, x.Number })
            .IsUnique()
            .HasDatabaseName("uq_budgets_user_number");

        builder.HasIndex(x => new { x.UserId, x.Status, x.CreatedAt })
            .IsDescending(false, false, true)
            .HasDatabaseName("ix_budgets_user_status_date");

        builder.HasIndex(x => x.LayoutId)
            .HasDatabaseName("ix_budgets_layout");
    }
}
