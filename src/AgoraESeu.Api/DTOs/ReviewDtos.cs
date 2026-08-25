namespace AgoraESeu.Api.DTOs;

public record CreateReviewRequest(string ListingId, string ReviewedId, int Rating, string? Comment, string Type);

public record ReviewResponse(
    string Id,
    int Rating,
    string? Comment,
    string Type,
    DateTime CreatedAt,
    UserBriefDto Reviewer
);

