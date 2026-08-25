namespace AgoraESeu.Domain.Entities;

public class ListingPhoto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ListingId { get; set; }
    public string Url { get; set; } = string.Empty;
    public int Position { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Listing Listing { get; set; } = null!;
}

