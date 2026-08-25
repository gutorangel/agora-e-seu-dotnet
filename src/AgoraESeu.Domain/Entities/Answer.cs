namespace AgoraESeu.Domain.Entities;

public class Answer
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string QuestionId { get; set; }
    public string UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Question Question { get; set; } = null!;
    public User User { get; set; } = null!;
}

