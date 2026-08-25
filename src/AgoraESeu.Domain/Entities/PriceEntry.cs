namespace AgoraESeu.Domain.Entities;

public class PriceEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ProductId { get; set; }
    public string Source { get; set; } = string.Empty; // "amazon", "kalunga", etc.
    public string? SourceUrl { get; set; }
    public decimal Price { get; set; }
    public DateTime CollectedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product Product { get; set; } = null!;
}

