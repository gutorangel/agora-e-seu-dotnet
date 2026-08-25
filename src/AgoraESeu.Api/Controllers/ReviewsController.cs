using System.Security.Claims;
using AgoraESeu.Api.DTOs;
using AgoraESeu.Domain.Entities;
using AgoraESeu.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgoraESeu.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db)
    {
        _db = db;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest req)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;

        // Check if already reviewed
        var existing = await _db.Reviews.AnyAsync(r =>
            r.ListingId == req.ListingId && r.ReviewerId == userId && r.Type == req.Type);
        if (existing)
            return Conflict(new { error = "Você já avaliou este item" });

        var review = new Review
        {
            ListingId = req.ListingId,
            ReviewerId = userId,
            ReviewedId = req.ReviewedId,
            Rating = req.Rating,
            Comment = req.Comment,
            Type = req.Type
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        return Created("", review);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserReviews(string userId)
    {
        var reviews = await _db.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.ReviewedId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var result = reviews.Select(r => new ReviewResponse(
            r.Id, r.Rating, r.Comment, r.Type, r.CreatedAt,
            new UserBriefDto(r.Reviewer.Id, r.Reviewer.Name, r.Reviewer.AvatarUrl)
        ));

        return Ok(result);
    }
}


