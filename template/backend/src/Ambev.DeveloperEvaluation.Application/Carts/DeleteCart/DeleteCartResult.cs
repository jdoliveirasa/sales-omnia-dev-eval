namespace Ambev.DeveloperEvaluation.Application.Carts.DeleteCart;

/// <summary>
/// Result of deleting a cart
/// </summary>
public class DeleteCartResult
{
    /// <summary>
    /// Cart ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Sale number
    /// </summary>
    public string SaleNumber { get; set; } = string.Empty;

    /// <summary>
    /// Status after cancellation
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Cancellation date
    /// </summary>
    public DateTime CancelledAt { get; set; }
}