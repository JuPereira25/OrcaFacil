using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrcaFacil.Api.Models.Entities;

namespace OrcaFacil.Infrastructure.Configurations;

public class BudgetItemConfiguration : IEntityTypeConfiguration<BudgetItem>
{
    public void Configure(EntityTypeBuilder<BudgetItem> builder)
    {
        builder.ToTable("budget_items", t =>
        {
            t.HasCheckConstraint("ck_items_quantity", "quantity > 0");
            t.HasCheckConstraint("ck_items_price", "unit_price >= 0");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityAlwaysColumn();

        builder.Property(x => x.Position).HasDefaultValue((short)0);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.Quantity).HasPrecision(12, 3);
        builder.Property(x => x.UnitPrice).HasPrecision(14, 2);

        builder.HasOne<Budget>()
            .WithMany()
            .HasForeignKey(x => x.BudgetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.BudgetId)
            .HasDatabaseName("ix_items_budget");
    }
}
