using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a product item in a sale.
/// This is a child entity of the Sale aggregate.
/// </summary>
public class SaleItem
{
    /// <summary>
    /// Gets the unique identifier for this sale item.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the external product reference with denormalized data.
    /// </summary>
    public ExternalIdentity Product { get; private set; }

    /// <summary>
    /// Gets the quantity of items sold.
    /// </summary>
    public uint Quantity { get; private set; }

    /// <summary>
    /// Gets the unit price of the product.
    /// </summary>
    public Money UnitPrice { get; private set; }

    /// <summary>
    /// Gets the discount applied to this item.
    /// </summary>
    public Discount Discount { get; private set; }

    /// <summary>
    /// Gets the total amount for this item (quantity * unit price - discount).
    /// </summary>
    public Money TotalAmount { get; private set; }

    /// <summary>
    /// Gets the status of the item (Active or Cancelled).
    /// </summary>
    public ItemStatus Status { get; private set; }

    /// <summary>
    /// Initializes a new instance of the SaleItem class.
    /// </summary>
    private SaleItem() { }

    /// <summary>
    /// Creates a new SaleItem with the specified parameters.
    /// </summary>
    /// <param name="product">The external product reference.</param>
    /// <param name="quantity">The quantity of items.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <exception cref="ArgumentNullException">Thrown when parameters are null.</exception>
    /// <exception cref="ArgumentException">Thrown when parameters are invalid.</exception>
    public static SaleItem Create(ExternalIdentity product, uint quantity, Money unitPrice)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (unitPrice == null)
            throw new ArgumentNullException(nameof(unitPrice));

        if (quantity == 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        if (quantity > 20)
            throw new ArgumentException("Cannot sell more than 20 identical items.", nameof(quantity));

        var item = new SaleItem
        {
            Id = Guid.NewGuid(),
            Product = product,
            Quantity = quantity,
            UnitPrice = unitPrice,
            Status = ItemStatus.Active
        };

        item.CalculateDiscount();
        item.CalculateTotalAmount();

        return item;
    }

    /// <summary>
    /// Calculates the appropriate discount based on quantity.
    /// Business Rules:
    /// - 4+ items: 10% discount
    /// - 10-20 items: 20% discount
    /// - Below 4 items: No discount
    /// </summary>
    private void CalculateDiscount()
    {
        if (Quantity >= 10 && Quantity <= 20)
        {
            Discount = new Discount(20);
        }
        else if (Quantity >= 4 && Quantity < 10)
        {
            Discount = new Discount(10);
        }
        else
        {
            Discount = new Discount(0);
        }
    }

    /// <summary>
    /// Calculates the total amount for this item.
    /// </summary>
    private void CalculateTotalAmount()
    {
        var subtotal = UnitPrice * (decimal)Quantity;
        TotalAmount = Discount.ApplyTo(subtotal);
    }

    /// <summary>
    /// Cancels this sale item.
    /// </summary>
    public void Cancel()
    {
        Status = ItemStatus.Cancelled;
    }

    /// <summary>
    /// Updates the quantity and recalculates discount and total.
    /// </summary>
    /// <param name="newQuantity">The new quantity.</param>
    /// <exception cref="ArgumentException">Thrown when quantity is invalid.</exception>
    public void UpdateQuantity(uint newQuantity)
    {
        if (newQuantity == 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(newQuantity));

        if (newQuantity > 20)
            throw new ArgumentException("Cannot sell more than 20 identical items.", nameof(newQuantity));

        Quantity = newQuantity;
        CalculateDiscount();
        CalculateTotalAmount();
    }
}   