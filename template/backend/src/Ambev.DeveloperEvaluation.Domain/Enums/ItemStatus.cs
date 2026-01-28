namespace Ambev.DeveloperEvaluation.Domain.Enums;

/// <summary>
/// Represents the status of a sale item.
/// </summary>
public enum ItemStatus
{
    /// <summary>
    /// The item is active and not cancelled.
    /// </summary>
    Active = 0,

    /// <summary>
    /// The item has been cancelled.
    /// </summary>
    Cancelled = 1
}