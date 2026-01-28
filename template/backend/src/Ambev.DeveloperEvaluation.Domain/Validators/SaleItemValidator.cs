using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validators;

/// <summary>
/// Validador para a entidade SaleItem.
/// Define as regras de validação para um item de venda.
/// </summary>
public class SaleItemValidator : AbstractValidator<SaleItem>
{
    public SaleItemValidator()
    {
        RuleFor(i => i.Product.ExternalId)
            .NotEmpty().WithMessage("ID do produto é obrigatório.");

        RuleFor(i => i.Product.Description)
            .NotEmpty().WithMessage("Nome do produto é obrigatório.")
            .Length(1, 100).WithMessage("Nome do produto deve ter entre 1 e 100 caracteres.");

        RuleFor(i => i.Quantity)
            .NotNull().WithMessage("Quantidade é obrigatória.")
            .Must(q => q > 0).WithMessage("Quantidade deve ser maior que zero.")
            .Must(q => q <= 20).WithMessage("Quantidade não pode ser maior que 20 itens.");

        RuleFor(i => i.UnitPrice)
            .NotNull().WithMessage("Preço unitário é obrigatório.")
            .Must(p => p.Amount > 0).WithMessage("Preço unitário deve ser maior que zero.");
    }
}