namespace AgoraESeu.Api.DTOs;

public record CreateDonationRequest(
    string Title,
    string? Author,
    string? Description,
    string? PhotoUrl,
    string? Condition,
    string? City,
    string? State
);

public record RequestDonationRequest(string? Message);
public record HandleDonationRequestDto(string Status); // "accepted" | "rejected"

public record DonationResponse(
    string Id,
    string Title,
    string? Author,
    string? Description,
    string? PhotoUrl,
    string? Condition,
    string? City,
    string? State,
    string Status,
    DateTime CreatedAt,
    DonorDto Donor
);

public record DonorDto(string Id, string Name, string? City, string? State);
public record DonationRequestResponse(string DonationId, string Status);

