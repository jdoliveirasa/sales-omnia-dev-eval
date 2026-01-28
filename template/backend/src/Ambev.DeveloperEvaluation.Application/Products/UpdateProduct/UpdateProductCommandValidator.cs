using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;

/// <summary>
/// Validator for UpdateProductCommand
/// </summary>
public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    /// <summary>
    /// Initializes validation rules for product update command
    /// </summary>
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEqual(Guid.Empty)
            .WithMessage("Product ID must not be empty");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .Length(3, 255)
            .WithMessage("Title must be between 3 and 255 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Price must be greater than 0");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required")
            .Length(10, 1000)
            .WithMessage("Description must be between 10 and 1000 characters");

        RuleFor(x => x.Category)
            .NotEmpty()
            .WithMessage("Category is required")
            .Length(3, 100)
            .WithMessage("Category must be between 3 and 100 characters");

        RuleFor(x => x.Image)
            .NotEmpty()
            .WithMessage("Image URL is required")
            .Must(x => Uri.TryCreate(x, UriKind.Absolute, out _))
            .WithMessage("Image must be a valid URL");

        RuleFor(x => x.Rating)
            .Must(x => x == null || (x.Rate >= 0 && x.Rate <= 5))
            .WithMessage("Rate must be between 0 and 5")
            .When(x => x.Rating != null);
    }
}