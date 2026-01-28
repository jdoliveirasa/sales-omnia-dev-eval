using AutoMapper;
using MediatR;
using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Application.Carts.CreateCart;

/// <summary>
/// Handler for processing CreateCartCommand requests
/// Creates a Sale with SaleItems based on the cart
/// </summary>
public class CreateCartHandler : IRequestHandler<CreateCartCommand, CreateCartResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public CreateCartHandler(
        ISaleRepository saleRepository,
        IProductRepository productRepository,
        IUserRepository userRepository,
        IMapper _mapper)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
        this._mapper = _mapper;
    }

    public async Task<CreateCartResult> Handle(CreateCartCommand command, CancellationToken cancellationToken)
    {
        // Validar se o usuário existe
        var user = await _userRepository.GetByIdAsync(command.UserId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException($"User with ID {command.UserId} not found");

        // Gerar número da venda (pode ser customizado)
        var saleNumber = $"SALE-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

        // Criar a venda
        var sale = Sale.Create(
            saleNumber,
            command.Date,
            new ExternalIdentity(command.UserId, user.Username),  // Customer
            new ExternalIdentity(Guid.NewGuid(), "Main Branch")  // Branch padrão
        );

        // Adicionar itens à venda
        foreach (var productCommand in command.Products)
        {
            var product = await _productRepository.GetByIdAsync(productCommand.ProductId, cancellationToken);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {productCommand.ProductId} not found");

            if (productCommand.Quantity <= 0)
                throw new ArgumentException($"Quantity must be greater than 0 for product {productCommand.ProductId}");

            sale.AddItem(
                new ExternalIdentity(product.Id, product.Title),
                (uint)productCommand.Quantity,
                new Money(product.Price)
            );
        }

        // Salvar a venda no repositório
        await _saleRepository.AddAsync(sale, cancellationToken);

        // Mapear para o resultado
        var result = new CreateCartResult
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            UserId = command.UserId,
            Date = sale.SaleDate,
            TotalAmount = sale.TotalAmount.Amount,
            Products = sale.Items.Select(item => new CartProductResult
            {
                ProductId = item.Product.ExternalId,
                Quantity = (int)item.Quantity,
                UnitPrice = item.UnitPrice.Amount,
                TotalAmount = item.TotalAmount.Amount,
                Discount = item.Discount.Percentage
            }).ToList()
        };

        return result;
    }
}