using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain;

/// <summary>
/// Provides methods for generating test data for CreateCartCommand using the Bogus library.
/// This class centralizes all test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class CreateCartHandlerTestData
{
    /// <summary>
    /// Configures the Faker to generate valid CreateCartCommand entities.
    /// The generated commands will have valid:
    /// - UserId (valid GUID)
    /// - Date (recent date)
    /// - Products (list of valid products)
    /// </summary>
    private static readonly Faker<CreateCartCommand> createCartHandlerFaker = new Faker<CreateCartCommand>()
        .RuleFor(c => c.UserId, f => Guid.NewGuid())
        .RuleFor(c => c.Date, f => f.Date.Recent(30))
        .RuleFor(c => c.Products, f => new List<CartProductCommand>
        {
            new CartProductCommand
            {
                ProductId = Guid.NewGuid(),
                Quantity = f.Random.Int(1, 20)
            },
            new CartProductCommand
            {
                ProductId = Guid.NewGuid(),
                Quantity = f.Random.Int(1, 20)
            }
        });

    /// <summary>
    /// Generates a valid CreateCartCommand with randomized data.
    /// The generated command will have all properties populated with valid values
    /// that meet the system's validation requirements.
    /// </summary>
    /// <returns>A valid CreateCartCommand with randomly generated data.</returns>
    public static CreateCartCommand GenerateValidCommand()
    {
        return createCartHandlerFaker.Generate();
    }

    /// <summary>
    /// Generates a CreateCartCommand with a single product.
    /// </summary>
    /// <returns>A CreateCartCommand with one product.</returns>
    public static CreateCartCommand GenerateCommandWithSingleProduct()
    {
        var faker = new Faker();
        return new CreateCartCommand
        {
            UserId = Guid.NewGuid(),
            Date = faker.Date.Recent(30),
            Products = new List<CartProductCommand>
            {
                new CartProductCommand
                {
                    ProductId = Guid.NewGuid(),
                    Quantity = faker.Random.Int(1, 10)
                }
            }
        };
    }

    /// <summary>
    /// Generates a CreateCartCommand with multiple products.
    /// </summary>
    /// <returns>A CreateCartCommand with multiple products.</returns>
    public static CreateCartCommand GenerateCommandWithMultipleProducts()
    {
        var faker = new Faker();
        var productCount = faker.Random.Int(3, 10);
        var products = new List<CartProductCommand>();

        for (int i = 0; i < productCount; i++)
        {
            products.Add(new CartProductCommand
            {
                ProductId = Guid.NewGuid(),
                Quantity = faker.Random.Int(1, 20)
            });
        }

        return new CreateCartCommand
        {
            UserId = Guid.NewGuid(),
            Date = faker.Date.Recent(30),
            Products = products
        };
    }
}