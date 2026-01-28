using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Provides methods for generating test data for Product entity using the Bogus library.
/// This class centralizes all test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class ProductTestData
{
    /// <summary>
    /// Configures the Faker to generate valid Product entities.
    /// The generated products will have valid:
    /// - Title (between 1 and 255 characters)
    /// - Price (positive decimal value)
    /// - Description (between 1 and 1000 characters)
    /// - Category (between 1 and 100 characters)
    /// - Image URL (valid URL format)
    /// - Rating (valid rate and count)
    /// </summary>
    private static readonly Faker<Product> ProductFaker = new Faker<Product>()
        .CustomInstantiator(f => new Product(
            f.Commerce.ProductName(),
            f.Commerce.ProductDescription(),
            f.Commerce.Categories(1)[0],
            f.Random.Decimal(1, 1000),
            f.Image.PicsumUrl()
        ))
        .RuleFor(p => p.Rating, f => new ProductRating
        {
            Rate = f.Random.Decimal(0, 5),
            Count = f.Random.Int(0, 1000)
        });

    /// <summary>
    /// Generates a valid Product entity with randomized data.
    /// The generated product will have all properties populated with valid values
    /// that meet the system's validation requirements.
    /// </summary>
    /// <returns>A valid Product entity with randomly generated data.</returns>
    public static Product GenerateValidProduct()
    {
        return ProductFaker.Generate();
    }

    /// <summary>
    /// Generates a valid product title.
    /// The generated title will:
    /// - Be between 1 and 255 characters
    /// - Contain valid product name format
    /// </summary>
    /// <returns>A valid product title.</returns>
    public static string GenerateValidTitle()
    {
        return new Faker().Commerce.ProductName();
    }

    /// <summary>
    /// Generates a valid product price.
    /// The generated price will:
    /// - Be a positive decimal value
    /// - Have maximum 2 decimal places
    /// </summary>
    /// <returns>A valid product price.</returns>
    public static decimal GenerateValidPrice()
    {
        return new Faker().Random.Decimal(1, 1000);
    }

    /// <summary>
    /// Generates a valid product description.
    /// The generated description will:
    /// - Be between 1 and 1000 characters
    /// - Contain meaningful product information
    /// </summary>
    /// <returns>A valid product description.</returns>
    public static string GenerateValidDescription()
    {
        return new Faker().Commerce.ProductDescription();
    }

    /// <summary>
    /// Generates a valid product category.
    /// The generated category will:
    /// - Be between 1 and 100 characters
    /// - Represent a valid product category
    /// </summary>
    /// <returns>A valid product category.</returns>
    public static string GenerateValidCategory()
    {
        return new Faker().Commerce.Categories(1)[0];
    }

    /// <summary>
    /// Generates a valid product image URL.
    /// The generated URL will:
    /// - Be a valid URL format
    /// - Point to an image resource
    /// </summary>
    /// <returns>A valid product image URL.</returns>
    public static string GenerateValidImageUrl()
    {
        return new Faker().Image.PicsumUrl();
    }

    /// <summary>
    /// Generates an invalid product title for testing negative scenarios.
    /// The generated title will be empty.
    /// </summary>
    /// <returns>An invalid product title.</returns>
    public static string GenerateInvalidTitle()
    {
        return string.Empty;
    }

    /// <summary>
    /// Generates an invalid product price for testing negative scenarios.
    /// The generated price will be negative or zero.
    /// </summary>
    /// <returns>An invalid product price.</returns>
    public static decimal GenerateInvalidPrice()
    {
        return new Faker().Random.Decimal(-100, 0);
    }

    /// <summary>
    /// Generates a title that exceeds the maximum length limit.
    /// The generated title will be longer than 255 characters.
    /// </summary>
    /// <returns>A title that exceeds the maximum length limit.</returns>
    public static string GenerateLongTitle()
    {
        return new Faker().Random.String2(256);
    }

    /// <summary>
    /// Generates a description that exceeds the maximum length limit.
    /// The generated description will be longer than 1000 characters.
    /// </summary>
    /// <returns>A description that exceeds the maximum length limit.</returns>
    public static string GenerateLongDescription()
    {
        return new Faker().Random.String2(1001);
    }

    /// <summary>
    /// Generates a category that exceeds the maximum length limit.
    /// The generated category will be longer than 100 characters.
    /// </summary>
    /// <returns>A category that exceeds the maximum length limit.</returns>
    public static string GenerateLongCategory()
    {
        return new Faker().Random.String2(101);
    }

    /// <summary>
    /// Generates an image URL that exceeds the maximum length limit.
    /// The generated URL will be longer than 500 characters.
    /// </summary>
    /// <returns>An image URL that exceeds the maximum length limit.</returns>
    public static string GenerateLongImageUrl()
    {
        return new Faker().Random.String2(501);
    }
}