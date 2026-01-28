namespace Ambev.DeveloperEvaluation.Domain.Enums;

/// <summary>
/// Represents the status of a sale.
/// </summary>
public enum SaleStatus
{
    /// <summary>
    /// The sale is active and not cancelled.
    /// </summary>
    Active = 0,

    /// <summary>
    /// The sale has been cancelled.
    /// </summary>
    Cancelled = 1
}   