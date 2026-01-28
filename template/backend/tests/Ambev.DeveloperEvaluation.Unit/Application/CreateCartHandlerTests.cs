using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="CreateCartHandler"/> class.
/// </summary>
public class CreateCartHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly CreateCartHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCartHandlerTests"/> class.
    /// Sets up the test dependencies and creates fake data generators.
    /// </summary>
    public CreateCartHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _productRepository = Substitute.For<IProductRepository>();
        _userRepository = Substitute.For<IUserRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new CreateCartHandler(_saleRepository, _productRepository, _userRepository, _mapper);
    }

    /// <summary>
    /// Tests that a valid cart creation request is handled successfully.
    /// </summary>
    [Fact(DisplayName = "Given valid cart data When creating cart Then returns success response")]
    public async Task Handle_ValidRequest_ReturnsSuccessResponse()
    {
        // Given
        var command = CreateCartHandlerTestData.GenerateValidCommand();
        var user = new User
        {
            Id = command.UserId,
            Username = "testuser",
            Email = "test@test.com"
        };

        var products = command.Products.Select(p => new Product
        {
            Id = p.ProductId,
            Title = "Test Product",
            Price = 10m
        }).ToList();

        var result = new CreateCartResult
        {
            Id = Guid.NewGuid(),
            SaleNumber = "SALE-12345",
            UserId = command.UserId,
            Date = command.Date,
            TotalAmount = 100m,
            TotalItems = command.Products.Count
        };

        _userRepository.GetByIdAsync(command.UserId, Arg.Any<CancellationToken>())
            .Returns(user);

        foreach (var product in command.Products)
        {
            _productRepository.GetByIdAsync(product.ProductId, Arg.Any<CancellationToken>())
                .Returns(products.First(p => p.Id == product.ProductId));
        }

        _mapper.Map<CreateCartResult>(Arg.Any<Sale>()).Returns(result);

        _saleRepository.AddAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => Task.FromResult(callInfo.Arg<Sale>()));

        // When
        var createCartResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createCartResult.Should().NotBeNull();
        createCartResult.Id.Should().NotBeEmpty();
        await _saleRepository.Received(1).AddAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that repository is called with correct parameters.
    /// </summary>
    [Fact(DisplayName = "Given valid cart When creating Then repository should be called")]
    public async Task Handle_ValidCart_CallsRepository()
    {
        // Given
        var command = CreateCartHandlerTestData.GenerateValidCommand();
        var user = new User
        {
            Id = command.UserId,
            Username = "testuser"
        };

        var products = command.Products.Select(p => new Product
        {
            Id = p.ProductId,
            Title = "Test Product",
            Price = 10m
        }).ToList();

        _userRepository.GetByIdAsync(command.UserId, Arg.Any<CancellationToken>())
            .Returns(user);

        foreach (var product in command.Products)
        {
            _productRepository.GetByIdAsync(product.ProductId, Arg.Any<CancellationToken>())
                .Returns(products.First(p => p.Id == product.ProductId));
        }

        _mapper.Map<CreateCartResult>(Arg.Any<Sale>()).Returns(new CreateCartResult());

        _saleRepository.AddAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => Task.FromResult(callInfo.Arg<Sale>()));

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        await _saleRepository.Received(1).AddAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
        await _userRepository.Received(1).GetByIdAsync(command.UserId, Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that all products are validated before creating cart.
    /// </summary>
    [Fact(DisplayName = "Given cart with products When creating Then all products should be validated")]
    public async Task Handle_CartWithProducts_ValidatesAllProducts()
    {
        // Given
        var command = CreateCartHandlerTestData.GenerateCommandWithMultipleProducts();
        var user = new User
        {
            Id = command.UserId,
            Username = "testuser"
        };

        var products = command.Products.Select(p => new Product
        {
            Id = p.ProductId,
            Title = "Test Product",
            Price = 10m
        }).ToList();

        _userRepository.GetByIdAsync(command.UserId, Arg.Any<CancellationToken>())
            .Returns(user);

        foreach (var product in command.Products)
        {
            _productRepository.GetByIdAsync(product.ProductId, Arg.Any<CancellationToken>())
                .Returns(products.First(p => p.Id == product.ProductId));
        }

        _mapper.Map<CreateCartResult>(Arg.Any<Sale>()).Returns(new CreateCartResult());

        _saleRepository.AddAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => Task.FromResult(callInfo.Arg<Sale>()));

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        foreach (var product in command.Products)
        {
            await _productRepository.Received(1).GetByIdAsync(product.ProductId, Arg.Any<CancellationToken>());
        }
    }
}