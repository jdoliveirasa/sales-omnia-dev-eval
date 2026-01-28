using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Ambev.DeveloperEvaluation.Domain.Entities;
using System.Reflection;

namespace Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;

/// <summary>
/// Handler for updating a cart (sale)
/// </summary>
public class UpdateCartHandler : IRequestHandler<UpdateCartCommand, UpdateCartResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;

    public UpdateCartHandler(
        ISaleRepository saleRepository,
        IProductRepository productRepository)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
    }

    public async Task<UpdateCartResult> Handle(UpdateCartCommand command, CancellationToken cancellationToken)
    {
        // Buscar a venda existente
        var sale = await _saleRepository.GetByIdAsync(command.Id, cancellationToken);
        if (sale == null)
            throw new KeyNotFoundException($"Cart with ID {command.Id} not found");

        // Verificar se a venda pode ser modificada
        if (!sale.CanBeCancelled)
            throw new InvalidOperationException("This cart cannot be modified because it has been cancelled");

        // Deletar a venda antiga completamente do banco
        await _saleRepository.DeleteAsync(command.Id, cancellationToken);

        // Criar nova venda com o MESMO ID
        var saleNumber = sale.SaleNumber; // Manter o mesmo número

        var newSale = Sale.Create(
            saleNumber,
            command.Date,
            sale.Customer,  // Manter mesmo customer
            sale.Branch     // Manter mesma branch
        );

        // Forçar o mesmo ID usando reflexão (corrigido para evitar warning de nulidade)
        var baseType = typeof(Sale).BaseType;
        if (baseType != null)
        {
            var idProperty = baseType.GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
            if (idProperty != null && idProperty.CanWrite)
            {
                idProperty.SetValue(newSale, command.Id);
            }
        }

        // Adicionar os novos itens
        foreach (var productCommand in command.Products)
        {
            var product = await _productRepository.GetByIdAsync(productCommand.ProductId, cancellationToken);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {productCommand.ProductId} not found");

            newSale.AddItem(
                new ExternalIdentity(product.Id, product.Title),
                (uint)productCommand.Quantity,
                new Money(product.Price)
            );
        }

        // Adicionar como nova entidade
        await _saleRepository.AddAsync(newSale, cancellationToken);

        // Retornar resultado
        return new UpdateCartResult
        {
            Id = newSale.Id,
            SaleNumber = newSale.SaleNumber,
            UserId = newSale.Customer.ExternalId,
            CustomerName = newSale.Customer.Description,
            Date = newSale.SaleDate,
            TotalAmount = newSale.TotalAmount.Amount,
            Status = newSale.Status.ToString(),
            Items = newSale.Items.Select(item => new UpdateCartItemResult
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