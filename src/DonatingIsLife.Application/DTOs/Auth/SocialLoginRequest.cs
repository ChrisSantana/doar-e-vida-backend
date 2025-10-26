namespace DonatingIsLife.Application.DTOs.Auth;

public class SocialLoginRequest
{
    public string Provider { get; set; } = string.Empty; // "google" or "apple"
    public string IdToken { get; set; } = string.Empty;
    public string? ProviderRefreshToken { get; set; }
}
