namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

/// <summary>
/// Represents a monetary value with currency.
/// </summary>
public sealed class Money : IEquatable<Money>
{
    /// <summary>
    /// Gets the amount value.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Private parameterless constructor for EF Core.
    /// </summary>
    private Money() { }

    /// <summary>
    /// Initializes a new instance of the Money class.
    /// </summary>
    /// <param name="amount">The amount value.</param>
    /// <exception cref="ArgumentException">Thrown when amount is negative.</exception>
    public Money(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative.", nameof(amount));

        Amount = Math.Round(amount, 2);
    }

    /// <summary>
    /// Adds two Money values.
    /// </summary>
    public static Money operator +(Money left, Money right)
    {
        if (left == null || right == null)
            throw new ArgumentNullException(nameof(left));

        return new Money(left.Amount + right.Amount);
    }

    /// <summary>
    /// Subtracts two Money values.
    /// </summary>
    public static Money operator -(Money left, Money right)
    {
        if (left == null || right == null)
            throw new ArgumentNullException(nameof(left));

        return new Money(left.Amount - right.Amount);
    }

    /// <summary>
    /// Multiplies a Money value by a decimal.
    /// </summary>
    public static Money operator *(Money left, decimal right)
    {
        if (left == null)
            throw new ArgumentNullException(nameof(left));

        return new Money(left.Amount * right);
    }

    public override bool Equals(object? obj) => Equals(obj as Money);

    public bool Equals(Money? other)
    {
        return other != null && Amount == other.Amount;
    }

    public override int GetHashCode() => Amount.GetHashCode();

    public override string ToString() => $"R$ {Amount:F2}";
}

//namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

///// <summary>
///// Represents a monetary value with currency.
///// </summary>
//public sealed class Money : IEquatable<Money>
//{
//    /// <summary>
//    /// Gets the amount value.
//    /// </summary>
//    public decimal Amount { get; }

//    /// <summary>
//    /// Initializes a new instance of the Money class.
//    /// </summary>
//    /// <param name="amount">The amount value.</param>
//    /// <exception cref="ArgumentException">Thrown when amount is negative.</exception>
//    public Money(decimal amount)
//    {
//        if (amount < 0)
//            throw new ArgumentException("Amount cannot be negative.", nameof(amount));

//        Amount = Math.Round(amount, 2);
//    }

//    /// <summary>
//    /// Adds two Money values.
//    /// </summary>
//    public static Money operator +(Money left, Money right)
//    {
//        if (left == null || right == null)
//            throw new ArgumentNullException(nameof(left));

//        return new Money(left.Amount + right.Amount);
//    }

//    /// <summary>
//    /// Subtracts two Money values.
//    /// </summary>
//    public static Money operator -(Money left, Money right)
//    {
//        if (left == null || right == null)
//            throw new ArgumentNullException(nameof(left));

//        return new Money(left.Amount - right.Amount);
//    }

//    /// <summary>
//    /// Multiplies a Money value by a decimal.
//    /// </summary>
//    public static Money operator *(Money left, decimal right)
//    {
//        if (left == null)
//            throw new ArgumentNullException(nameof(left));

//        return new Money(left.Amount * right);
//    }

//    public override bool Equals(object? obj) => Equals(obj as Money);

//    public bool Equals(Money? other)
//    {
//        return other != null && Amount == other.Amount;
//    }

//    public override int GetHashCode() => Amount.GetHashCode();

//    public override string ToString() => $"R$ {Amount:F2}";
//}   