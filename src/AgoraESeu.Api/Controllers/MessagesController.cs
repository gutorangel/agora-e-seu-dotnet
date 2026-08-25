using System.Security.Claims;
using AgoraESeu.Api.DTOs;
using AgoraESeu.Domain.Entities;
using AgoraESeu.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgoraESeu.Api.Controllers;

[ApiController]
[Route("api/messages")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly AppDbContext _db;

    public MessagesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Send([FromBody] SendMessageRequest req)
    {
        var userId = GetUserId();

        var msg = new Message
        {
            ListingId = req.ListingId,
            SenderId = userId,
            ReceiverId = req.ReceiverId,
            Content = req.Content
        };

        _db.Messages.Add(msg);
        await _db.SaveChangesAsync();

        return Created("", new MessageDto(msg.Id, msg.SenderId, msg.Content, msg.CreatedAt, msg.ReadAt));
    }

    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations()
    {
        var userId = GetUserId();

        // Get distinct conversations (grouped by listing + other user)
        var messages = await _db.Messages
            .Include(m => m.Listing)
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        var conversations = messages
            .GroupBy(m => new { m.ListingId, OtherUserId = m.SenderId == userId ? m.ReceiverId : m.SenderId })
            .Select(g =>
            {
                var last = g.First();
                var otherUser = last.SenderId == userId ? last.Receiver : last.Sender;
                var unread = g.Any(m => m.ReceiverId == userId && m.ReadAt == null);

                return new ConversationDto(
                    last.Id,
                    new ListingBriefDto(last.Listing.Id, last.Listing.Title),
                    new UserBriefDto(otherUser.Id, otherUser.Name, otherUser.AvatarUrl),
                    new LastMessageDto(last.Content, last.CreatedAt, last.SenderId == userId),
                    unread
                );
            })
            .ToList();

        return Ok(conversations);
    }

    [HttpGet("conversation/{listingId}/{otherUserId}")]
    public async Task<IActionResult> GetConversation(string listingId, string otherUserId)
    {
        var userId = GetUserId();

        var messages = await _db.Messages
            .Where(m => m.ListingId == listingId &&
                ((m.SenderId == userId && m.ReceiverId == otherUserId) ||
                 (m.SenderId == otherUserId && m.ReceiverId == userId)))
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        // Mark as read
        var unread = messages.Where(m => m.ReceiverId == userId && m.ReadAt == null);
        foreach (var msg in unread)
            msg.ReadAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(messages.Select(m => new MessageDto(m.Id, m.SenderId, m.Content, m.CreatedAt, m.ReadAt)));
    }

    private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
}


