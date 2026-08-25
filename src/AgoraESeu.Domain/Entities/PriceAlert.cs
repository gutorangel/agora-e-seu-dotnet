namespace AgoraESeu.Domain.Entities;

public class PriceAlert
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public string ProductId { get; set; }
    public decimal? TargetPrice { get; set; }
    public bool Notified { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

