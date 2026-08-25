namespace AgoraESeu.Domain.Entities;

public class Listing
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string SellerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Condition { get; set; } = "new"; // "new" | "used"
    public int CategoryId { get; set; }
    public string Status { get; set; } = "active"; // active, sold, paused, removed
    public string? City { get; set; }
    public string? State { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User Seller { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<ListingPhoto> Photos { get; set; } = new List<ListingPhoto>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

