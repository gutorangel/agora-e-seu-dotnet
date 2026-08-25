namespace AgoraESeu.Api.Services.PriceCollector;

/// <summary>
/// Orchestrates all registered price providers and aggregates results.
/// Equivalent to PriceCollector class in the Node.js version.
/// </summary>
public class PriceCollectorService
{
    private readonly IEnumerable<IPriceProvider> _providers;
    private readonly ILogger<PriceCollectorService> _logger;

    public PriceCollectorService(IEnumerable<IPriceProvider> providers, ILogger<PriceCollectorService> logger)
    {
        _providers = providers;
        _logger = logger;
    }

    public async Task<List<PriceResult>> CollectAllAsync(string query)
    {
        _logger.LogInformation("[PriceCollector] Buscando preços para: \"{Query}\"", query);

        var tasks = _providers.Select(async provider =>
        {
            try
            {
                return await provider.FetchPricesAsync(query);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PriceCollector] Falha no provider {Provider}", provider.Name);
                return new List<PriceResult>();
            }
        });

        var results = await Task.WhenAll(tasks);
        var allPrices = results.SelectMany(r => r).OrderBy(r => r.Price).ToList();

        _logger.LogInformation("[PriceCollector] Total: {Count} resultados", allPrices.Count);
        return allPrices;
    }
}
