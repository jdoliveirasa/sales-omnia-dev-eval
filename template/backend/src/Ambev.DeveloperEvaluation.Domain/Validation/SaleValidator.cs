using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

/// <summary>
/// Validator for the Sale entity.
/// Validates all sale properties according to business rules.
/// </summary>
public class SaleValidator : AbstractValidator<Sale>
{
    public SaleValidator()
    {
        RuleFor(s => s.SaleNumber)
            .NotEmpty()
            .WithMessage("Sale number is required.")
            .MaximumLength(50)
            .WithMessage("Sale number cannot exceed 50 characters.");

        RuleFor(s => s.SaleDate)
            .NotEmpty()
            .WithMessage("Sale date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Sale date cannot be in the future.");

        RuleFor(s => s.Customer)
            .NotNull()
            .WithMessage("Customer is required.");

        RuleFor(s => s.Branch)
            .NotNull()
            .WithMessage("Branch is required.");

        RuleFor(s => s.TotalAmount)
            .NotNull()
            .WithMessage("Total amount is required.");

        RuleFor(s => s.Items)
            .Must(items => items.Count > 0)
            .WithMessage("Sale must contain at least one item.");
    }
}