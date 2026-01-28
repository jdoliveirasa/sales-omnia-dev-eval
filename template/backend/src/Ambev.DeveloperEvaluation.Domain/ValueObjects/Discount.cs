namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

/// <summary>
/// Represents a discount percentage with business rule validation.
/// </summary>
public sealed class Discount : IEquatable<Discount>
{
    /// <summary>
    /// Gets the discount percentage (0-100).
    /// </summary>
    public decimal Percentage { get; private set; }

    /// <summary>
    /// Private parameterless constructor for EF Core.
    /// </summary>
    private Discount() { }

    /// <summary>
    /// Initializes a new instance of the Discount class.
    /// </summary>
    /// <param name="percentage">The discount percentage (0-100).</param>
    /// <exception cref="ArgumentException">Thrown when percentage is invalid.</exception>
    public Discount(decimal percentage)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100.", nameof(percentage));

        Percentage = Math.Round(percentage, 2);
    }

    /// <summary>
    /// Applies the discount to a Money value.
    /// </summary>
    public Money ApplyTo(Money value)
    {
        if (value == null)
            throw new ArgumentNullException(nameof(value));

        var discountAmount = value.Amount * (Percentage / 100);
        return new Money(value.Amount - discountAmount);
    }

    /// <summary>
    /// Calculates the discount amount for a given value.
    /// </summary>
    public Money CalculateDiscountAmount(Money value)
    {
        if (value == null)
            throw new ArgumentNullException(nameof(value));

        return new Money(value.Amount * (Percentage / 100));
    }

    public override bool Equals(object? obj) => Equals(obj as Discount);

    public bool Equals(Discount? other)
    {
        return other != null && Percentage == other.Percentage;
    }

    public override int GetHashCode() => Percentage.GetHashCode();

    public override string ToString() => $"{Percentage}%";
}