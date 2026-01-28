using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Application.Carts.DeleteCart;

/// <summary>
/// Handler for deleting (cancelling) a cart
/// </summary>
public class DeleteCartHandler : IRequestHandler<DeleteCartCommand, DeleteCartResult>
{
    private readonly ISaleRepository _saleRepository;

    public DeleteCartHandler(ISaleRepository saleRepository)
    {
        _saleRepository = saleRepository;
    }

    public async Task<DeleteCartResult> Handle(DeleteCartCommand request, CancellationToken cancellationToken)
    {
        // Buscar a venda
        var sale = await _saleRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (sale == null)
            throw new KeyNotFoundException($"Cart with ID {request.Id} not found");

        // Verificar se pode ser cancelada
        if (!sale.CanBeCancelled)
            throw new InvalidOperationException("This cart has already been cancelled");

        // Cancelar a venda (isso cancela todos os itens automaticamente)
        sale.Cancel();

        // Atualizar no repositório
        await _saleRepository.UpdateAsync(sale, cancellationToken);

        // Retornar resultado
        return new DeleteCartResult
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            Status = sale.Status.ToString(),
            CancelledAt = DateTime.UtcNow
        };
    }
}