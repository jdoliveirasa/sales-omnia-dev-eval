using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;

/// <summary>
/// Validator for CreateCartRequest
/// </summary>
public class CreateCartRequestValidator : AbstractValidator<CreateCartRequest>
{
    /// <summary>
    /// Initializes validation rules for cart creation
    /// </summary>
    public CreateCartRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required");

        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Date is required");

        RuleFor(x => x.Products)
            .NotEmpty()
            .WithMessage("At least one product is required")
            .Must(x => x.Count > 0)
            .WithMessage("Products list cannot be empty");

        RuleForEach(x => x.Products)
            .SetValidator(new CartProductValidator());
    }
}

/// <summary>
/// Validator for CartProductRequest
/// </summary>
public class CartProductValidator : AbstractValidator<CartProductRequest>
{
    /// <summary>
    /// Initializes validation rules for cart product
    /// </summary>
    public CartProductValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0");
    }
}