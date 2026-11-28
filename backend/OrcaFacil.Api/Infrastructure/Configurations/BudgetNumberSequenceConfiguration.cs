using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrcaFacil.Api.Models.Entities;
using OrcaFacil.Models.Entities;

namespace OrcaFacil.Infrastructure.Configurations;

public class BudgetNumberSequenceConfiguration : IEntityTypeConfiguration<BudgetNumberSequence>
{
    public void Configure(EntityTypeBuilder<BudgetNumberSequence> builder)
    {
        builder.ToTable("budget_number_sequences", t =>
        {
            t.HasCheckConstraint(
                "ck_budget_sequence_number",
                "last_number >= 0"
            );
        });

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.LastNumber).HasDefaultValue(0);

        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<BudgetNumberSequence>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
