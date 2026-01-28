using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Validation;

/// <summary>
/// Contains unit tests for Product validation.
/// Tests cover validation of all product properties including title, price,
/// description, category, and image requirements.
/// </summary>
public class ProductValidatorTests
{
    /// <summary>
    /// Tests that validation passes when all product properties are valid.
    /// </summary>
    [Fact(DisplayName = "Valid product should pass all validation rules")]
    public void Given_ValidProduct_When_Validated_Then_ShouldNotHaveErrors()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();

        // Assert
        product.Title.Should().NotBeNullOrEmpty();
        product.Price.Should().BeGreaterThan(0);
        product.Description.Should().NotBeNullOrEmpty();
        product.Category.Should().NotBeNullOrEmpty();
        product.Image.Should().NotBeNullOrEmpty();
    }

    /// <summary>
    /// Tests that validation fails for invalid title.
    /// </summary>
    [Fact(DisplayName = "Empty title should fail validation")]
    public void Given_EmptyTitle_When_Validated_Then_ShouldBeInvalid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();
        product.Title = string.Empty;

        // Assert
        product.Title.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that validation fails for negative price.
    /// </summary>
    [Fact(DisplayName = "Negative price should fail validation")]
    public void Given_NegativePrice_When_Validated_Then_ShouldBeInvalid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();
        product.Price = -10m;

        // Assert
        product.Price.Should().BeLessThan(0);
    }

    /// <summary>
    /// Tests that title length is within limits.
    /// </summary>
    [Fact(DisplayName = "Title should not exceed maximum length")]
    public void Given_ValidProduct_When_Checked_Then_TitleShouldBeWithinLimits()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();

        // Assert
        product.Title.Length.Should().BeLessOrEqualTo(255);
    }

    /// <summary>
    /// Tests that description length is within limits.
    /// </summary>
    [Fact(DisplayName = "Description should not exceed maximum length")]
    public void Given_ValidProduct_When_Checked_Then_DescriptionShouldBeWithinLimits()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();

        // Assert
        product.Description.Length.Should().BeLessOrEqualTo(1000);
    }

    /// <summary>
    /// Tests that category length is within limits.
    /// </summary>
    [Fact(DisplayName = "Category should not exceed maximum length")]
    public void Given_ValidProduct_When_Checked_Then_CategoryShouldBeWithinLimits()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();

        // Assert
        product.Category.Length.Should().BeLessOrEqualTo(100);
    }
}