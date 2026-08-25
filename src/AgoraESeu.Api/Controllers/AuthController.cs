using System.Security.Claims;
using AgoraESeu.Api.DTOs;
using AgoraESeu.Api.Services;
using AgoraESeu.Domain.Entities;
using AgoraESeu.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace AgoraESeu.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext db, ITokenService tokenService, ILogger<AuthController> logger)
    {
        _db = db;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        var existing = await _db.Users.AnyAsync(u => u.Email == req.Email);
        if (existing)
            return Conflict(new { error = "E-mail já cadastrado" });

        var user = new User
        {
            Name = req.Name,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password, 12),
            Provider = "email"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id, user.Email);

        _logger.LogInformation("[Auth] REGISTER userId={UserId}", user.Id);

        return Created("", new AuthResponse(
            new UserDto(user.Id, user.Name, user.Email, user.AvatarUrl, user.Reputation, user.City, user.State, user.CreatedAt),
            accessToken,
            refreshToken
        ));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user == null || string.IsNullOrEmpty(user.PasswordHash))
            return Unauthorized(new { error = "E-mail ou senha incorretos" });

        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { error = "E-mail ou senha incorretos" });

        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id, user.Email);

        _logger.LogInformation("[Auth] LOGIN userId={UserId}", user.Id);

        return Ok(new AuthResponse(
            new UserDto(user.Id, user.Name, user.Email, user.AvatarUrl, user.Reputation, user.City, user.State, user.CreatedAt),
            accessToken,
            refreshToken
        ));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest req)
    {
        var principal = _tokenService.ValidateRefreshToken(req.RefreshToken);
        if (principal == null)
            return Unauthorized(new { error = "Refresh token inválido ou expirado" });

        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return Unauthorized(new { error = "Usuário não encontrado" });

        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id, user.Email);

        return Ok(new TokenResponse(accessToken, refreshToken));
    }

    [HttpPost("social")]
    public async Task<IActionResult> SocialLogin([FromBody] SocialLoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);

        if (user != null)
        {
            if (string.IsNullOrEmpty(user.ProviderId))
            {
                user.Provider = req.Provider;
                user.ProviderId = req.ProviderId;
                user.AvatarUrl = req.AvatarUrl ?? user.AvatarUrl;
                await _db.SaveChangesAsync();
            }
        }
        else
        {
            user = new User
            {
                Name = req.Name ?? req.Email.Split('@')[0],
                Email = req.Email,
                Provider = req.Provider,
                ProviderId = req.ProviderId,
                AvatarUrl = req.AvatarUrl
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id, user.Email);

        return Ok(new AuthResponse(
            new UserDto(user.Id, user.Name, user.Email, user.AvatarUrl, user.Reputation, user.City, user.State, user.CreatedAt),
            accessToken,
            refreshToken
        ));
    }

    [HttpPost("forgot-password")]
    public IActionResult ForgotPassword([FromBody] ForgotPasswordRequest req)
    {
        // Always returns success to not reveal if email exists
        return Ok(new { message = "Se o e-mail existir, você receberá um link de recuperação." });
    }

    [HttpPost("reset-password")]
    public IActionResult ResetPassword([FromBody] ResetPasswordRequest req)
    {
        // TODO: Implement with proper token storage
        return Ok(new { message = "Senha alterada com sucesso!" });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return NotFound(new { error = "Usuário não encontrado" });

        return Ok(new { user = new UserDto(user.Id, user.Name, user.Email, user.AvatarUrl, user.Reputation, user.City, user.State, user.CreatedAt) });
    }
}


