using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validators;

/// <summary>
/// Validador para a entidade Sale.
/// Define as regras de validação para uma venda.
/// </summary>
public class SaleValidator : AbstractValidator<Sale>
{
    public SaleValidator()
    {
        RuleFor(s => s.SaleNumber)
            .NotEmpty().WithMessage("Número da venda é obrigatório.")
            .Length(1, 50).WithMessage("Número da venda deve ter entre 1 e 50 caracteres.");

        RuleFor(s => s.SaleDate)
            .NotEmpty().WithMessage("Data da venda é obrigatória.")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Data da venda não pode ser no futuro.");

        RuleFor(s => s.Customer.ExternalId)
            .NotEmpty().WithMessage("ID do cliente é obrigatório.");

        RuleFor(s => s.Customer.Description)
            .NotEmpty().WithMessage("Nome do cliente é obrigatório.")
            .Length(1, 100).WithMessage("Nome do cliente deve ter entre 1 e 100 caracteres.");

        RuleFor(s => s.Branch.ExternalId)
            .NotEmpty().WithMessage("ID da filial é obrigatório.");

        RuleFor(s => s.Branch.Description)
            .NotEmpty().WithMessage("Nome da filial é obrigatório.")
            .Length(1, 100).WithMessage("Nome da filial deve ter entre 1 e 100 caracteres.");

        RuleFor(s => s.Items)
            .NotEmpty().WithMessage("Uma venda deve ter pelo menos um item.");
    }
}