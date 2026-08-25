using AgoraESeu.Api.DTOs;
using AgoraESeu.Api.Services.PriceCollector;
using AgoraESeu.Domain.Entities;
using AgoraESeu.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgoraESeu.Api.Controllers;

[ApiController]
[Route("api/scraper")]
public class ScraperController : ControllerBase
{
    private readonly PriceCollectorService _collector;
    private readonly AppDbContext _db;

    public ScraperController(PriceCollectorService collector, AppDbContext db)
    {
        _collector = collector;
        _db = db;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(new { error = "Query parameter \"q\" obrigatório" });

        var results = await _collector.CollectAllAsync(q);

        // Calcular economia
        EconomyDto? economy = null;
        if (results.Count >= 2)
        {
            var min = results.Min(r => r.Price);
            var max = results.Max(r => r.Price);
            economy = new EconomyDto(
                (max - min).ToString("F2"),
                (int)((max - min) / max * 100),
                results.FirstOrDefault(r => r.Price == min)?.Source,
                results.FirstOrDefault(r => r.Price == max)?.Source
            );
        }

        return Ok(new ScraperSearchResponse(
            q,
            results.Count,
            economy,
            results.Select(r => new ScraperResultDto(r.ProductName, r.Price.ToString("F2"), r.SourceUrl, r.Source, r.ImageUrl)).ToList()
        ));
    }

    [HttpPost("collect")]
    public async Task<IActionResult> Collect([FromBody] CollectRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Query))
            return BadRequest(new { error = "Campo \"query\" obrigatório" });

        var results = await _collector.CollectAllAsync(req.Query);
        if (results.Count == 0)
            return Ok(new { message = $"Nenhum resultado para \"{req.Query}\"" });

        // Find or create category
        int categoryId = 1;
        if (!string.IsNullOrWhiteSpace(req.CategorySlug))
        {
            var cat = await _db.Categories.FirstOrDefaultAsync(c => c.Slug == req.CategorySlug);
            if (cat != null) categoryId = cat.Id;
        }

        // Upsert product
        var slug = new string(req.Query.ToLower().Replace(' ', '-').Where(c => char.IsLetterOrDigit(c) || c == '-').ToArray()).Substring(0, Math.Min(200, req.Query.Length));
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Slug == slug);

        if (product == null)
        {
            product = new Product
            {
                Name = req.Query,
                Slug = slug,
                CategoryId = categoryId,
                ImageUrl = results.FirstOrDefault()?.ImageUrl
            };
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }
        else
        {
            product.ImageUrl = results.FirstOrDefault()?.ImageUrl ?? product.ImageUrl;
        }

        // Save prices
        foreach (var result in results)
        {
            _db.PriceEntries.Add(new PriceEntry
            {
                ProductId = product.Id,
                Source = result.Source,
                SourceUrl = result.SourceUrl,
                Price = result.Price
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = $"Preços coletados e salvos para \"{req.Query}\"" });
    }
}


