using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

/// <summary>
/// Validator for the SaleItem entity.
/// Validates all sale item properties according to business rules.
/// </summary>
public class SaleItemValidator : AbstractValidator<SaleItem>
{
    public SaleItemValidator()
    {
        RuleFor(i => i.Product)
            .NotNull()
            .WithMessage("Product is required.");

        RuleFor(i => i.Quantity)
            .GreaterThan(0u)
            .WithMessage("Quantity must be greater than zero.")
            .LessThanOrEqualTo(20u)
            .WithMessage("Cannot sell more than 20 identical items.");

        RuleFor(i => i.UnitPrice)
            .NotNull()
            .WithMessage("Unit price is required.");

        RuleFor(i => i.Discount)
            .NotNull()
            .WithMessage("Discount is required.");

        RuleFor(i => i.TotalAmount)
            .NotNull()
            .WithMessage("Total amount is required.");
    }
}