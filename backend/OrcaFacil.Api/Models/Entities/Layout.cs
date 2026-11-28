namespace OrcaFacil.Api.Models.Entities;

public class Layout
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string Name { get; set; } = null!;
    public long BackgroundFileId { get; set; }
    public long? ThumbnailFileId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
}