namespace AgoraESeu.Api.Services.PriceCollector;

public record PriceResult(string ProductName, decimal Price, string SourceUrl, string Source, string? ImageUrl);

public interface IPriceProvider
{
    string Name { get; }
    Task<List<PriceResult>> FetchPricesAsync(string query);
    Task<bool> HealthCheckAsync();
}
