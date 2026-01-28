namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

/// <summary>
/// Represents the rating information for a product.
/// This is an owned value object that contains the average rating and review count.
/// </summary>
public class ProductRating
{
    /// <summary>
    /// Gets the average rating score.
    /// Must be a value between 0 and 5 with one decimal place.
    /// </summary>
    public decimal Rate { get; set; }

    /// <summary>
    /// Gets the number of reviews/ratings.
    /// Must be a non-negative integer.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Initializes a new instance of the ProductRating class.
    /// </summary>
    public ProductRating()
    {
        Rate = 0;
        Count = 0;
    }

    /// <summary>
    /// Initializes a new instance of the ProductRating class with specified values.
    /// </summary>
    /// <param name="rate">The average rating score (0-5)</param>
    /// <param name="count">The number of reviews</param>
    public ProductRating(decimal rate, int count)
    {
        Rate = rate;
        Count = count;
    }
}