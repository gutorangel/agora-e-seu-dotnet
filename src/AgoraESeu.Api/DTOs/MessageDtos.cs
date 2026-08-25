namespace AgoraESeu.Api.DTOs;

public record SendMessageRequest(string ListingId, string ReceiverId, string Content);

public record ConversationDto(
    string Id,
    ListingBriefDto Listing,
    UserBriefDto OtherUser,
    LastMessageDto LastMessage,
    bool Unread
);

public record ListingBriefDto(string Id, string Title);
public record UserBriefDto(string Id, string Name, string? AvatarUrl);
public record LastMessageDto(string Content, DateTime CreatedAt, bool IsFromMe);

public record MessageDto(string Id, string SenderId, string Content, DateTime CreatedAt, DateTime? ReadAt);

