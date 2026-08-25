namespace AgoraESeu.Domain.Entities;

public class DonationRequest
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string DonationId { get; set; }
    public string RequesterId { get; set; }
    public string? Message { get; set; }
    public string Status { get; set; } = "pending"; // pending, accepted, rejected
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Donation Donation { get; set; } = null!;
    public User Requester { get; set; } = null!;
}

