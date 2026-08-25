using System.Security.Claims;
using AgoraESeu.Api.DTOs;
using AgoraESeu.Domain.Entities;
using AgoraESeu.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgoraESeu.Api.Controllers;

[ApiController]
[Route("api")]
public class QuestionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public QuestionsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("listings/{listingId}/questions")]
    public async Task<IActionResult> GetQuestions(string listingId)
    {
        var questions = await _db.Questions
            .Include(q => q.User)
            .Include(q => q.Answers).ThenInclude(a => a.User)
            .Where(q => q.ListingId == listingId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

        var result = questions.Select(q => new QuestionResponse(
            q.Id, q.Content, q.CreatedAt,
            new UserBriefDto(q.User.Id, q.User.Name, q.User.AvatarUrl),
            q.Answers.OrderBy(a => a.CreatedAt).Select(a => new AnswerResponse(
                a.Id, a.Content, a.CreatedAt,
                new UserBriefDto(a.User.Id, a.User.Name, a.User.AvatarUrl)
            )).ToList()
        ));

        return Ok(result);
    }

    [Authorize]
    [HttpPost("listings/{listingId}/questions")]
    public async Task<IActionResult> CreateQuestion(string listingId, [FromBody] CreateQuestionRequest req)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;

        var question = new Question
        {
            ListingId = listingId,
            UserId = userId,
            Content = req.Content
        };

        _db.Questions.Add(question);
        await _db.SaveChangesAsync();

        return Created("", new { id = question.Id, content = question.Content, createdAt = question.CreatedAt });
    }

    [Authorize]
    [HttpPost("questions/{questionId}/answer")]
    public async Task<IActionResult> AnswerQuestion(string questionId, [FromBody] CreateAnswerRequest req)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;

        var question = await _db.Questions.Include(q => q.Listing).FirstOrDefaultAsync(q => q.Id == questionId);
        if (question == null)
            return NotFound(new { error = "Pergunta não encontrada" });

        // Only the seller can answer
        if (question.Listing.SellerId != userId)
            return Forbid();

        var answer = new Answer
        {
            QuestionId = questionId,
            UserId = userId,
            Content = req.Content
        };

        _db.Answers.Add(answer);
        await _db.SaveChangesAsync();

        return Created("", new { id = answer.Id, content = answer.Content, createdAt = answer.CreatedAt });
    }
}


