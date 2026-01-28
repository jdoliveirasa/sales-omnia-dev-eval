using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Products.ListProducts;

/// <summary>
/// Validator for ListProductsCommand
/// </summary>
public class ListProductsValidator : AbstractValidator<ListProductsCommand>
{
    /// <summary>
    /// Initializes validation rules for listing products
    /// </summary>
    public ListProductsValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Size)
            .GreaterThan(0)
            .WithMessage("Size must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Size cannot exceed 100 items per page");
    }
}