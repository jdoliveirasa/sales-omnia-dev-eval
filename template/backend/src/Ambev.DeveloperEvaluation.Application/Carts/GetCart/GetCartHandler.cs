using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Application.Carts.GetCart;

/// <summary>
/// Handler for getting a cart by ID
/// </summary>
public class GetCartHandler : IRequestHandler<GetCartCommand, GetCartResult>
{
    private readonly ISaleRepository _saleRepository;

    public GetCartHandler(ISaleRepository saleRepository)
    {
        _saleRepository = saleRepository;
    }

    public async Task<GetCartResult> Handle(GetCartCommand request, CancellationToken cancellationToken)
    {
        var sale = await _saleRepository.GetByIdAsync(request.Id, cancellationToken);

        if (sale == null)
            throw new KeyNotFoundException($"Cart with ID {request.Id} not found");

        return new GetCartResult
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            UserId = sale.Customer.ExternalId,
            CustomerName = sale.Customer.Description,
            BranchName = sale.Branch.Description,
            Date = sale.SaleDate,
            TotalAmount = sale.TotalAmount.Amount,
            Status = sale.Status.ToString(),
            Items = sale.Items.Select(item => new CartItemDto
            {
                Id = item.Id,
                ProductId = item.Product.ExternalId,
                ProductName = item.Product.Description, // Corrigido aqui
                Quantity = (int)item.Quantity,
                UnitPrice = item.UnitPrice.Amount,
                Discount = item.Discount.CalculateDiscountAmount(item.UnitPrice).Amount,
                TotalAmount = item.TotalAmount.Amount,
                Status = item.Status.ToString()
            }).ToList()
        };
    }
}