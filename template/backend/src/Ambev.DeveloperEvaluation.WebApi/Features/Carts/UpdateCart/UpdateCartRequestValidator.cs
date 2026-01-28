using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;

/// <summary>
/// Validator for UpdateCartRequest
/// </summary>
public class UpdateCartRequestValidator : AbstractValidator<UpdateCartRequest>
{
    /// <summary>
    /// Initializes validation rules for cart update
    /// </summary>
    public UpdateCartRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID must not be empty");

        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Date is required");

        RuleFor(x => x.Products)
            .NotEmpty()
            .WithMessage("At least one product is required")
            .Must(x => x.Count > 0)
            .WithMessage("Products list cannot be empty");

        RuleForEach(x => x.Products)
            .SetValidator(new UpdateCartProductValidator());
    }
}

/// <summary>
/// Validator for UpdateCartProductRequest
/// </summary>
public class UpdateCartProductValidator : AbstractValidator<UpdateCartProductRequest>
{
    /// <summary>
    /// Initializes validation rules for cart product
    /// </summary>
    public UpdateCartProductValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID must not be empty");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0");
    }
}