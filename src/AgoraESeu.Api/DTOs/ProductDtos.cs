namespace AgoraESeu.Api.DTOs;

public record ProductResponse(
    string Id,
    string Name,
    string Slug,
    string? ImageUrl,
    CategoryDto Category,
    decimal? LowestPrice,
    decimal? HighestPrice,
    int SourceCount
);

public record PriceEntryDto(string Id, string Source, string? SourceUrl, decimal Price, DateTime CollectedAt);

public record ProductDetailResponse(
    string Id,
    string Name,
    string Slug,
    string? ImageUrl,
    CategoryDto Category,
    List<PriceEntryDto> LatestPrices
);

public record PriceHistoryResponse(
    string ProductId,
    string ProductName,
    List<PriceEntryDto> History
);

public record CreatePriceAlertRequest(decimal? TargetPrice);

