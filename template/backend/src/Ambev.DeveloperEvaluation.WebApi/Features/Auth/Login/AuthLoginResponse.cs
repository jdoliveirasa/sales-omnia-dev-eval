namespace Ambev.DeveloperEvaluation.WebApi.Features.Auth.Login;

/// <summary>
/// Response model for authentication (login)
/// </summary>
public class AuthLoginResponse
{
    /// <summary>
    /// Authentication token
    /// </summary>
    public string Token { get; set; } = string.Empty;
}