namespace AgoraESeu.Domain.Entities;

public class Review
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ListingId { get; set; }
    public string ReviewerId { get; set; }
    public string ReviewedId { get; set; }
    public int Rating { get; set; } // 1-5
    public string? Comment { get; set; }
    public string Type { get; set; } = string.Empty; // "buyer_to_seller", "seller_to_buyer", "product"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Listing Listing { get; set; } = null!;
    public User Reviewer { get; set; } = null!;
    public User Reviewed { get; set; } = null!;
}

