namespace OrcaFacil.Models.Entities;
public class StoredFile
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string StorageKey { get; set; } = null!;
    public string MimeType { get; set; } = null!;
    public long SizeBytes { get; set; }
    public int? WidthPx { get; set; }
    public int? HeightPx { get; set; }
    public DateTimeOffset CreatedAt { get; set;}

}