namespace AgoraESeu.Api.DTOs;

// ─── Request DTOs ────────────────────────────────────────

public record RegisterRequest(string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record RefreshRequest(string RefreshToken);
public record SocialLoginRequest(string Provider, string ProviderId, string Email, string? Name, string? AvatarUrl);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Token, string Password);

// ─── Response DTOs ───────────────────────────────────────

public record AuthResponse(UserDto User, string AccessToken, string RefreshToken);
public record TokenResponse(string AccessToken, string RefreshToken);
public record UserDto(string Id, string Name, string Email, string? AvatarUrl, decimal Reputation, string? City, string? State, DateTime CreatedAt);

