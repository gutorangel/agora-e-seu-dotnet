namespace AgoraESeu.Domain.Entities;

public class Donation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string DonorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Condition { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string Status { get; set; } = "available"; // available, reserved, donated
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User Donor { get; set; } = null!;
    public ICollection<DonationRequest> Requests { get; set; } = new List<DonationRequest>();
}

