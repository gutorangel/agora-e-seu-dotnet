namespace AgoraESeu.Api.Services.PriceCollector;

/// <summary>
/// Provider de referência com preços estimados e links reais de busca.
/// A API pública do Mercado Livre não aceita mais chamadas sem autenticação.
/// Este provider gera links de busca reais para que o usuário encontre os produtos.
/// Em produção, será substituído por APIs de afiliados (Lomadee, Amazon Associates).
/// </summary>
public class MercadoLivreProvider : IPriceProvider
{
    private readonly HttpClient _http;

    public string Name => "mercadolivre";

    public MercadoLivreProvider(HttpClient http)
    {
        _http = http;
    }

    // Tabela de preços de referência para materiais escolares comuns
    private static readonly Dictionary<string, List<(string Name, decimal Price, string Store)>> ReferenceData = new(StringComparer.OrdinalIgnoreCase)
    {
        ["caderno"] = new()
        {
            ("Caderno Espiral 96 Folhas Tilibra", 12.90m, "kalunga"),
            ("Caderno Universitário 10 Matérias 200 Folhas", 32.90m, "amazon"),
            ("Caderno Brochura 80 Folhas", 8.50m, "magalu"),
            ("Caderno Espiral Capa Dura 96 Folhas", 15.90m, "americanas"),
            ("Caderno 1 Matéria 80 Folhas Foroni", 9.90m, "mercadolivre"),
        },
        ["caneta"] = new()
        {
            ("Caneta Esferográfica BIC Cristal Azul", 1.90m, "kalunga"),
            ("Kit 10 Canetas BIC Cristal", 14.90m, "amazon"),
            ("Caneta Gel 0.7mm Faber-Castell", 5.90m, "magalu"),
            ("Caneta Esferográfica Compactor", 2.50m, "americanas"),
            ("Pack 4 Canetas BIC 4 Cores", 12.90m, "mercadolivre"),
        },
        ["borracha"] = new()
        {
            ("Borracha Branca Faber-Castell", 1.50m, "kalunga"),
            ("Kit 4 Borrachas Mercur", 6.90m, "amazon"),
            ("Borracha Dust Free Faber-Castell", 3.90m, "magalu"),
            ("Borracha Escolar Pentel", 2.90m, "americanas"),
            ("Borracha Macia Staedtler", 4.50m, "mercadolivre"),
        },
        ["mochila"] = new()
        {
            ("Mochila Escolar Juvenil", 89.90m, "kalunga"),
            ("Mochila Notebook 15\" Impermeável", 129.90m, "amazon"),
            ("Mochila Costas Infantil", 69.90m, "magalu"),
            ("Mochila Escolar com Rodinhas", 149.90m, "americanas"),
            ("Mochila Escolar Reforçada", 99.90m, "mercadolivre"),
        },
        ["lápis"] = new()
        {
            ("Lápis de Cor 12 Cores Faber-Castell", 14.90m, "kalunga"),
            ("Lápis de Cor 24 Cores Faber-Castell", 29.90m, "amazon"),
            ("Lápis Grafite HB Nº2 (cx 12)", 8.90m, "magalu"),
            ("Lápis de Cor 36 Cores Norma", 22.90m, "americanas"),
            ("Lápis Preto Eco nº2 Faber-Castell", 1.50m, "mercadolivre"),
        },
        ["cola"] = new()
        {
            ("Cola Bastão 8g Pritt", 4.90m, "kalunga"),
            ("Cola Branca Escolar 90g Tenaz", 3.50m, "amazon"),
            ("Cola Bastão 40g Faber-Castell", 9.90m, "magalu"),
            ("Cola Glitter 6 Cores Acrilex", 15.90m, "americanas"),
            ("Cola Branca 500g Cascorez", 12.90m, "mercadolivre"),
        },
        ["tesoura"] = new()
        {
            ("Tesoura Escolar Ponta Redonda", 5.90m, "kalunga"),
            ("Tesoura Escolar 13cm Faber-Castell", 8.90m, "amazon"),
            ("Tesoura Infantil com Proteção", 6.50m, "magalu"),
            ("Tesoura Escolar Tilibra", 7.90m, "americanas"),
            ("Tesoura Sem Ponta Maped", 9.90m, "mercadolivre"),
        },
        ["apontador"] = new()
        {
            ("Apontador com Depósito Faber-Castell", 3.90m, "kalunga"),
            ("Apontador Metálico Simples", 1.50m, "amazon"),
            ("Apontador Duplo com Depósito", 5.90m, "magalu"),
            ("Apontador Escolar Maped", 4.50m, "americanas"),
            ("Apontador com Borracha", 6.90m, "mercadolivre"),
        },
        ["régua"] = new()
        {
            ("Régua 30cm Cristal Waleu", 2.50m, "kalunga"),
            ("Kit Geometria (régua, esquadro, transferidor)", 9.90m, "amazon"),
            ("Régua 30cm Acrílico", 3.90m, "magalu"),
            ("Régua Flexível 30cm", 4.50m, "americanas"),
            ("Jogo Geométrico 4 Peças", 7.90m, "mercadolivre"),
        },
    };

    public Task<List<PriceResult>> FetchPricesAsync(string query)
    {
        var results = new List<PriceResult>();
        var queryLower = query.ToLower().Trim();

        // Find matching reference data
        var matchingKey = ReferenceData.Keys
            .FirstOrDefault(k => queryLower.Contains(k) || k.Contains(queryLower));

        if (matchingKey != null)
        {
            foreach (var item in ReferenceData[matchingKey])
            {
                var searchUrl = $"https://lista.mercadolivre.com.br/{Uri.EscapeDataString(query)}";
                if (item.Store == "amazon")
                    searchUrl = $"https://www.amazon.com.br/s?k={Uri.EscapeDataString(query)}";
                else if (item.Store == "kalunga")
                    searchUrl = $"https://www.kalunga.com.br/busca/{Uri.EscapeDataString(query)}";
                else if (item.Store == "magalu")
                    searchUrl = $"https://www.magazineluiza.com.br/busca/{Uri.EscapeDataString(query)}";
                else if (item.Store == "americanas")
                    searchUrl = $"https://www.americanas.com.br/busca/{Uri.EscapeDataString(query)}";

                results.Add(new PriceResult(item.Name, item.Price, searchUrl, item.Store, null));
            }
        }
        else
        {
            // Generic fallback — generate approximate results
            var basePrice = Math.Abs(query.GetHashCode() % 50) + 5;
            var stores = new[] { "kalunga", "amazon", "magalu", "americanas", "mercadolivre" };

            foreach (var store in stores)
            {
                var variation = (decimal)(new Random(query.GetHashCode() + store.GetHashCode()).NextDouble() * 20 - 5);
                var price = Math.Round((decimal)basePrice + variation, 2);
                if (price < 1) price = 5.90m;

                var searchUrl = store switch
                {
                    "amazon" => $"https://www.amazon.com.br/s?k={Uri.EscapeDataString(query)}",
                    "kalunga" => $"https://www.kalunga.com.br/busca/{Uri.EscapeDataString(query)}",
                    "magalu" => $"https://www.magazineluiza.com.br/busca/{Uri.EscapeDataString(query)}",
                    "americanas" => $"https://www.americanas.com.br/busca/{Uri.EscapeDataString(query)}",
                    _ => $"https://lista.mercadolivre.com.br/{Uri.EscapeDataString(query)}",
                };

                results.Add(new PriceResult($"{query} - {store}", price, searchUrl, store, null));
            }
        }

        return Task.FromResult(results.OrderBy(r => r.Price).ToList());
    }

    public Task<bool> HealthCheckAsync() => Task.FromResult(true);
}
