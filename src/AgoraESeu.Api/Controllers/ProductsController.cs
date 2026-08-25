using System.Security.Claims;
using AgoraESeu.Api.DTOs;
using AgoraESeu.Domain.Entities;
using AgoraESeu.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgoraESeu.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.PriceEntries)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => EF.Functions.ILike(p.Name, $"%{q}%"));

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = products.Select(p =>
        {
            var latestPrices = p.PriceEntries.OrderByDescending(pe => pe.CollectedAt).Take(10).ToList();
            return new ProductResponse(
                p.Id, p.Name, p.Slug, p.ImageUrl,
                new CategoryDto(p.Category.Id, p.Category.Name, p.Category.Slug),
                latestPrices.Any() ? latestPrices.Min(pe => pe.Price) : null,
                latestPrices.Any() ? latestPrices.Max(pe => pe.Price) : null,
                latestPrices.Select(pe => pe.Source).Distinct().Count()
            );
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.PriceEntries.OrderByDescending(pe => pe.CollectedAt).Take(20))
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { error = "Produto não encontrado" });

        return Ok(new ProductDetailResponse(
            product.Id, product.Name, product.Slug, product.ImageUrl,
            new CategoryDto(product.Category.Id, product.Category.Name, product.Category.Slug),
            product.PriceEntries.Select(pe => new PriceEntryDto(pe.Id, pe.Source, pe.SourceUrl, pe.Price, pe.CollectedAt)).ToList()
        ));
    }

    [HttpGet("{id}/history")]
    public async Task<IActionResult> GetHistory(string id)
    {
        var product = await _db.Products
            .Include(p => p.PriceEntries.OrderByDescending(pe => pe.CollectedAt).Take(100))
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(new { error = "Produto não encontrado" });

        return Ok(new PriceHistoryResponse(
            product.Id, product.Name,
            product.PriceEntries.Select(pe => new PriceEntryDto(pe.Id, pe.Source, pe.SourceUrl, pe.Price, pe.CollectedAt)).ToList()
        ));
    }

    [Authorize]
    [HttpPost("{id}/alert")]
    public async Task<IActionResult> CreateAlert(string id, [FromBody] CreatePriceAlertRequest req)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;

        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return NotFound(new { error = "Produto não encontrado" });

        var existing = await _db.PriceAlerts.AnyAsync(a => a.UserId == userId && a.ProductId == id && !a.Notified);
        if (existing)
            return Conflict(new { error = "Você já tem um alerta ativo para este produto" });

        var alert = new PriceAlert
        {
            UserId = userId,
            ProductId = id,
            TargetPrice = req.TargetPrice
        };

        _db.PriceAlerts.Add(alert);
        await _db.SaveChangesAsync();

        return Created("", alert);
    }
}


