using System.Security.Claims;
using AgoraESeu.Api.DTOs;
using AgoraESeu.Domain.Entities;
using AgoraESeu.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgoraESeu.Api.Controllers;

[ApiController]
[Route("api/donations")]
public class DonationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public DonationsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetDonations()
    {
        var donations = await _db.Donations
            .Include(d => d.Donor)
            .Where(d => d.Status == "available")
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        var result = donations.Select(d => new DonationResponse(
            d.Id, d.Title, d.Author, d.Description, d.PhotoUrl, d.Condition, d.City, d.State, d.Status, d.CreatedAt,
            new DonorDto(d.Donor.Id, d.Donor.Name, d.Donor.City, d.Donor.State)
        ));

        return Ok(new { data = result });
    }

    [Authorize]
    [HttpGet("my-requests")]
    public async Task<IActionResult> GetMyRequests()
    {
        var userId = GetUserId();
        var requests = await _db.DonationRequests
            .Where(r => r.RequesterId == userId)
            .Select(r => new DonationRequestResponse(r.DonationId, r.Status))
            .ToListAsync();

        return Ok(requests);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDonationRequest req)
    {
        var userId = GetUserId();

        var donation = new Donation
        {
            DonorId = userId,
            Title = req.Title,
            Author = req.Author,
            Description = req.Description,
            PhotoUrl = req.PhotoUrl,
            Condition = req.Condition,
            City = req.City,
            State = req.State
        };

        _db.Donations.Add(donation);
        await _db.SaveChangesAsync();

        var created = await _db.Donations.Include(d => d.Donor).FirstAsync(d => d.Id == donation.Id);
        return Created("", new DonationResponse(
            created.Id, created.Title, created.Author, created.Description, created.PhotoUrl,
            created.Condition, created.City, created.State, created.Status, created.CreatedAt,
            new DonorDto(created.Donor.Id, created.Donor.Name, created.Donor.City, created.Donor.State)
        ));
    }

    [Authorize]
    [HttpPost("{id}/request")]
    public async Task<IActionResult> RequestDonation(string id, [FromBody] RequestDonationRequest req)
    {
        var userId = GetUserId();

        var donation = await _db.Donations.FindAsync(id);
        if (donation == null)
            return NotFound(new { error = "Doação não encontrada" });

        if (donation.DonorId == userId)
            return BadRequest(new { error = "Você não pode solicitar sua própria doação" });

        var existing = await _db.DonationRequests.AnyAsync(r => r.DonationId == id && r.RequesterId == userId);
        if (existing)
            return Conflict(new { error = "Você já solicitou esta doação" });

        var request = new DonationRequest
        {
            DonationId = id,
            RequesterId = userId,
            Message = req.Message
        };

        _db.DonationRequests.Add(request);
        await _db.SaveChangesAsync();

        return Created("", request);
    }

    [Authorize]
    [HttpPut("{id}/request/{reqId}")]
    public async Task<IActionResult> HandleRequest(string id, string reqId, [FromBody] HandleDonationRequestDto req)
    {
        var userId = GetUserId();

        var donation = await _db.Donations.FirstOrDefaultAsync(d => d.Id == id && d.DonorId == userId);
        if (donation == null)
            return NotFound(new { error = "Doação não encontrada ou sem permissão" });

        var donationReq = await _db.DonationRequests.FindAsync(reqId);
        if (donationReq == null || donationReq.DonationId != id)
            return NotFound(new { error = "Solicitação não encontrada" });

        donationReq.Status = req.Status;
        if (req.Status == "accepted")
            donation.Status = "reserved";

        await _db.SaveChangesAsync();
        return Ok(new { message = "Solicitação atualizada" });
    }

    private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
}


