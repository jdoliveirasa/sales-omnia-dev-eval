using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

/// <summary>
/// Domain event raised when a sale is cancelled.
/// </summary>
public sealed class SaleCancelledEvent
{
    /// <summary>
    /// Gets the sale that was cancelled.
    /// </summary>
    public Sale Sale { get; }

    /// <summary>
    /// Gets the timestamp when the event was created.
    /// </summary>
    public DateTime OccurredAt { get; }

    /// <summary>
    /// Initializes a new instance of the SaleCancelledEvent.
    /// </summary>
    /// <param name="sale">The sale that was cancelled.</param>
    public SaleCancelledEvent(Sale sale)
    {
        Sale = sale ?? throw new ArgumentNullException(nameof(sale));
        OccurredAt = DateTime.UtcNow;
    }
}