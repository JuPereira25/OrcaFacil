namespace OrcaFacil.Api.Models.Entities;

public class BudgetStatusHistory
{
    public long Id { get; set; }
    public long BudgetId { get; set; }
    public short? FromStatus { get; set; }
    public short ToStatus { get; set; }
    public DateTimeOffset ChangedAt { get; set; }
}