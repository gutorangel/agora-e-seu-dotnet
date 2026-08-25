namespace AgoraESeu.Domain.Entities;

public class Product
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Category Category { get; set; } = null!;
    public ICollection<PriceEntry> PriceEntries { get; set; } = new List<PriceEntry>();
    public ICollection<PriceAlert> PriceAlerts { get; set; } = new List<PriceAlert>();
}

