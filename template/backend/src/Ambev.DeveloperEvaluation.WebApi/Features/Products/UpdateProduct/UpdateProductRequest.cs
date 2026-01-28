using System.ComponentModel.DataAnnotations;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProduct;

/// <summary>
/// Request model for updating a product
/// </summary>
public class UpdateProductRequest
{
    /// <summary>
    /// Product title
    /// </summary>
    [Required(ErrorMessage = "Title is required")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 255 characters")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Product price
    /// </summary>
    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    /// <summary>
    /// Product description
    /// </summary>
    [Required(ErrorMessage = "Description is required")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 1000 characters")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Product category
    /// </summary>
    [Required(ErrorMessage = "Category is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Category must be between 3 and 100 characters")]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Product image URL
    /// </summary>
    [Required(ErrorMessage = "Image URL is required")]
    [Url(ErrorMessage = "Image must be a valid URL")]
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// Product rating
    /// </summary>
    public UpdateProductRatingRequest? Rating { get; set; }
}

/// <summary>
/// Product rating update request model
/// </summary>
public class UpdateProductRatingRequest
{
    /// <summary>
    /// Rating value (0-5)
    /// </summary>
    [Range(0, 5, ErrorMessage = "Rate must be between 0 and 5")]
    public decimal Rate { get; set; }

    /// <summary>
    /// Number of ratings
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "Count must be greater than or equal to 0")]
    public int Count { get; set; }
}