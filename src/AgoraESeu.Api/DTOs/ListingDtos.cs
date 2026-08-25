namespace AgoraESeu.Api.DTOs;

// ─── Request DTOs ────────────────────────────────────────

public record CreateListingRequest(
    string Title,
    string? Description,
    decimal Price,
    string Condition,
    int CategoryId,
    string? City,
    string? State,
    List<string>? Photos
);

public record UpdateListingRequest(
    string? Title,
    string? Description,
    decimal? Price,
    string? Condition,
    int? CategoryId,
    string? City,
    string? State,
    string? Status
);

// ─── Response DTOs ───────────────────────────────────────

public record ListingResponse(
    string Id,
    string Title,
    string? Description,
    decimal Price,
    string Condition,
    string Status,
    string? City,
    string? State,
    DateTime CreatedAt,
    List<PhotoDto> Photos,
    CategoryDto Category,
    SellerDto Seller
);

public record PhotoDto(string Id, string Url, int Position);
public record CategoryDto(int Id, string Name, string Slug);
public record SellerDto(string Id, string Name, decimal Reputation);

public record ListingsPageResponse(List<ListingResponse> Data, int Total, int Page, int PageSize);

