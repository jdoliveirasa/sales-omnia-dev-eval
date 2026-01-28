using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

/// <summary>
/// Domain event raised when a sale item is cancelled.
/// </summary>
public sealed class ItemCancelledEvent
{
    /// <summary>
    /// Gets the sale containing the cancelled item.
    /// </summary>
    public Sale Sale { get; }

    /// <summary>
    /// Gets the ID of the cancelled item.
    /// </summary>
    public Guid ItemId { get; }

    /// <summary>
    /// Gets the timestamp when the event was created.
    /// </summary>
    public DateTime OccurredAt { get; }

    /// <summary>
    /// Initializes a new instance of the ItemCancelledEvent.
    /// </summary>
    /// <param name="sale">The sale containing the item.</param>
    /// <param name="itemId">The ID of the cancelled item.</param>
    public ItemCancelledEvent(Sale sale, Guid itemId)
    {
        Sale = sale ?? throw new ArgumentNullException(nameof(sale));
        ItemId = itemId;
        OccurredAt = DateTime.UtcNow;
    }
}