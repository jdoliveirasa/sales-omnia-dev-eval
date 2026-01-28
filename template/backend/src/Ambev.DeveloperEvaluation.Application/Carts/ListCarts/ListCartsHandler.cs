using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Application.Carts.ListCarts;

/// <summary>
/// Handler for listing carts
/// </summary>
public class ListCartsHandler : IRequestHandler<ListCartsCommand, ListCartsResult>
{
    private readonly ISaleRepository _saleRepository;

    public ListCartsHandler(ISaleRepository saleRepository)
    {
        _saleRepository = saleRepository;
    }

    public async Task<ListCartsResult> Handle(ListCartsCommand request, CancellationToken cancellationToken)
    {
        var (sales, total) = await _saleRepository.GetAllAsync(request.Page, request.Size, cancellationToken);

        var cartDtos = sales.Select(sale => new CartDto
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            UserId = sale.Customer.ExternalId,
            // CustomerName = sale.Customer.Name,
            CustomerName = sale.Customer.Description,
            Date = sale.SaleDate,
            TotalAmount = sale.TotalAmount.Amount,
            Status = sale.Status.ToString(),
            ItemCount = sale.GetActiveItemCount()
        }).ToList();

        var totalPages = (int)Math.Ceiling((double)total / request.Size);

        return new ListCartsResult
        {
            Data = cartDtos,
            TotalItems = total,
            CurrentPage = request.Page,
            TotalPages = totalPages
        };
    }
}