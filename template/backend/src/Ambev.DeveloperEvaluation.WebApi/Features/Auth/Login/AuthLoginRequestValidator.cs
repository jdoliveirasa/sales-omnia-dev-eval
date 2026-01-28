using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Auth.Login;

/// <summary>
/// Validator for AuthLoginRequest
/// </summary>
public class AuthLoginRequestValidator : AbstractValidator<AuthLoginRequest>
{
    /// <summary>
    /// Initializes validation rules for authentication request
    /// </summary>
    public AuthLoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("Username is required")
            .Length(3, 50)
            .WithMessage("Username must be between 3 and 50 characters");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required")
            .Length(8, 100)
            .WithMessage("Password must be between 8 and 100 characters");
    }
}