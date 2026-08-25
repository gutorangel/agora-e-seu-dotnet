using System.Security.Claims;
using AgoraESeu.Api.DTOs;
using AgoraESeu.Domain.Entities;
using AgoraESeu.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgoraESeu.Api.Controllers;

[ApiController]
[Route("api/listings")]
public class ListingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ListingsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return Ok(categories.Select(c => new CategoryDto(c.Id, c.Name, c.Slug)));
    }

    [HttpGet]
    public async Task<IActionResult> GetListings(
        [FromQuery] string? q,
        [FromQuery] string? condition,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = _db.Listings
            .Include(l => l.Photos)
            .Include(l => l.Category)
            .Include(l => l.Seller)
            .Where(l => l.Status == "active")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(l => EF.Functions.ILike(l.Title, $"%{q}%"));

        if (!string.IsNullOrWhiteSpace(condition))
            query = query.Where(l => l.Condition == condition);

        if (minPrice.HasValue)
            query = query.Where(l => l.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(l => l.Price <= maxPrice.Value);

        var total = await query.CountAsync();
        var listings = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var data = listings.Select(l => MapToResponse(l)).ToList();
        return Ok(new ListingsPageResponse(data, total, page, pageSize));
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyListings()
    {
        var userId = GetUserId();
        var listings = await _db.Listings
            .Include(l => l.Photos)
            .Include(l => l.Category)
            .Include(l => l.Seller)
            .Where(l => l.SellerId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        return Ok(listings.Select(l => MapToResponse(l)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var listing = await _db.Listings
            .Include(l => l.Photos)
            .Include(l => l.Category)
            .Include(l => l.Seller)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (listing == null)
            return NotFound(new { error = "Anúncio não encontrado" });

        return Ok(MapToResponse(listing));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateListingRequest req)
    {
        var userId = GetUserId();

        var listing = new Listing
        {
            SellerId = userId,
            Title = req.Title,
            Description = req.Description,
            Price = req.Price,
            Condition = req.Condition,
            CategoryId = req.CategoryId,
            City = req.City,
            State = req.State
        };

        _db.Listings.Add(listing);

        if (req.Photos?.Any() == true)
        {
            for (int i = 0; i < req.Photos.Count; i++)
            {
                _db.ListingPhotos.Add(new ListingPhoto
                {
                    ListingId = listing.Id,
                    Url = req.Photos[i],
                    Position = i
                });
            }
        }

        await _db.SaveChangesAsync();

        var created = await _db.Listings
            .Include(l => l.Photos)
            .Include(l => l.Category)
            .Include(l => l.Seller)
            .FirstAsync(l => l.Id == listing.Id);

        return Created($"/api/listings/{listing.Id}", MapToResponse(created));
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateListingRequest req)
    {
        var userId = GetUserId();
        var listing = await _db.Listings.FirstOrDefaultAsync(l => l.Id == id && l.SellerId == userId);
        if (listing == null)
            return NotFound(new { error = "Anúncio não encontrado ou sem permissão" });

        if (req.Title != null) listing.Title = req.Title;
        if (req.Description != null) listing.Description = req.Description;
        if (req.Price.HasValue) listing.Price = req.Price.Value;
        if (req.Condition != null) listing.Condition = req.Condition;
        if (req.CategoryId.HasValue) listing.CategoryId = req.CategoryId.Value;
        if (req.City != null) listing.City = req.City;
        if (req.State != null) listing.State = req.State;
        if (req.Status != null) listing.Status = req.Status;
        listing.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Anúncio atualizado" });
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var userId = GetUserId();
        var listing = await _db.Listings.FirstOrDefaultAsync(l => l.Id == id && l.SellerId == userId);
        if (listing == null)
            return NotFound(new { error = "Anúncio não encontrado ou sem permissão" });

        listing.Status = "removed";
        await _db.SaveChangesAsync();
        return Ok(new { message = "Anúncio removido" });
    }

    private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)!.Value;

    private static ListingResponse MapToResponse(Listing l) => new(
        l.Id, l.Title, l.Description, l.Price, l.Condition, l.Status,
        l.City, l.State, l.CreatedAt,
        l.Photos.OrderBy(p => p.Position).Select(p => new PhotoDto(p.Id, p.Url, p.Position)).ToList(),
        new CategoryDto(l.Category.Id, l.Category.Name, l.Category.Slug),
        new SellerDto(l.Seller.Id, l.Seller.Name, l.Seller.Reputation)
    );
}


