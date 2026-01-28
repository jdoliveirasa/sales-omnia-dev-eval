namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

/// <summary>
/// Representa quantidade de um produto com validação de regras de negócio.
/// Imutável e contém lógica de desconto baseada em quantidade.
/// </summary>
public sealed class Quantity : IEquatable<Quantity>
{
    public const int MaximumQuantity = 20;
    public const int DiscountTierOneMinimum = 4;
    public const int DiscountTierTwoMinimum = 10;

    public int Value { get; }

    private Quantity(int value)
    {
        if (value <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(value));

        if (value > MaximumQuantity)
            throw new ArgumentException($"Quantidade não pode ser maior que {MaximumQuantity}.", nameof(value));

        Value = value;
    }

    /// <summary>
    /// Cria uma nova instância de Quantity com validação.
    /// </summary>
    public static Quantity Create(int value) => new(value);

    /// <summary>
    /// Calcula o percentual de desconto baseado na quantidade.
    /// </summary>
    /// <returns>Percentual de desconto (0, 10 ou 20).</returns>
    public int CalculateDiscountPercentage()
    {
        return Value switch
        {
            >= DiscountTierTwoMinimum => 20, // 10-20 itens: 20%
            >= DiscountTierOneMinimum => 10,  // 4+ itens: 10%
            _ => 0                             // < 4 itens: sem desconto
        };
    }

    /// <summary>
    /// Verifica se a quantidade tem direito a desconto.
    /// </summary>
    public bool HasDiscount() => CalculateDiscountPercentage() > 0;

    public override bool Equals(object? obj) => Equals(obj as Quantity);

    public bool Equals(Quantity? other)
    {
        if (other is null)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode() => Value.GetHashCode();

    public static bool operator ==(Quantity? left, Quantity? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(Quantity? left, Quantity? right) => !(left == right);

    public override string ToString() => Value.ToString();
}