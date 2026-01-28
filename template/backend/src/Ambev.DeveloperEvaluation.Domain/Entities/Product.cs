using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a product in the system.
/// This entity follows domain-driven design principles and includes business rules validation.
/// </summary>
public class Product : BaseEntity
{
    /// <summary>
    /// Gets the product title.
    /// Must not be null or empty and should have a maximum length of 255 characters.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets the product price.
    /// Must be a positive decimal value with maximum 18 digits and 2 decimal places.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets the product description.
    /// Must not be null or empty and should have a maximum length of 1000 characters.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets the product category.
    /// Must not be null or empty and should have a maximum length of 100 characters.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Gets the product image URL.
    /// Must not be null or empty and should have a maximum length of 500 characters.
    /// </summary>
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// Gets the product rating information.
    /// Contains the average rating and count of reviews.
    /// </summary>
    public ProductRating Rating { get; set; } = new();

    /// <summary>
    /// Initializes a new instance of the Product class.
    /// </summary>
    public Product()
    {
    }

    /// <summary>
    /// Initializes a new instance of the Product class with specified values.
    /// </summary>
    public Product(string title, string description, string category, decimal price, string image)
    {
        Title = title;
        Description = description;
        Category = category;
        Price = price;
        Image = image;
        Rating = new ProductRating();
    }
}