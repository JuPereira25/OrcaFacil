namespace OrcaFacil.Api.Models.Entities;
public class Budget
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long? LayoutId { get; set; }
    public int Number { get; set; }
    public short Status { get; set; } = 1;
    public string CompanyName { get; set; } = null!;
    public string ClientName { get; set; } = null!;
    public string? ClientPhone { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly? ValidUntil { get; set; }
    public short? DiscountType { get; set; }
    public decimal? DiscountValue { get; set; }
    public string? Notes { get; set; }
    public decimal Total { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}