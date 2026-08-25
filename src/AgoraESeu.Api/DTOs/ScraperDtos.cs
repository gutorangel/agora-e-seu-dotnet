namespace AgoraESeu.Api.DTOs;

public record ScraperSearchResponse(
    string Query,
    int TotalResults,
    EconomyDto? Economy,
    List<ScraperResultDto> Results
);

public record EconomyDto(string SavedAmount, int SavedPercent, string? Cheapest, string? MostExpensive);

public record ScraperResultDto(string ProductName, string Price, string SourceUrl, string Source, string? ImageUrl);

public record CollectRequest(string Query, string? CategorySlug);

