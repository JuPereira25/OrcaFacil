namespace OrcaFacil.Api.Models.Entities;

public class BudgetItem
{
    public long Id { get; set; }
    public long BudgetId { get; set; }
    public short Position { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}