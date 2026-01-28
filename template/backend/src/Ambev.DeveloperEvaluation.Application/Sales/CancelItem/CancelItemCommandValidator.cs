using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelItem;

/// <summary>
/// Validador para o comando CancelItemCommand.
/// </summary>
public class CancelItemCommandValidator : AbstractValidator<CancelItemCommand>
{
    public CancelItemCommandValidator()
    {
        RuleFor(x => x.SaleId)
            .NotEmpty().WithMessage("O SaleId é obrigatório.");

        RuleFor(x => x.ItemId)
            .NotEmpty().WithMessage("O ItemId é obrigatório.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("O motivo do cancelamento é obrigatório.")
            .MaximumLength(250).WithMessage("O motivo do cancelamento deve ter no máximo 250 caracteres.");
    }
}