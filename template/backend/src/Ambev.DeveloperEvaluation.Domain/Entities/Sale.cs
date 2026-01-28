using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a sale aggregate root in the domain.
/// This is the primary entity for managing sales records with complete CRUD operations.
/// </summary>
public class Sale : AggregateRoot
{
    private List<SaleItem> _items = new();

    /// <summary>
    /// Gets the sale number.
    /// </summary>
    public string SaleNumber { get; private set; }

    /// <summary>
    /// Gets the date when the sale was made.
    /// </summary>
    public DateTime SaleDate { get; private set; }

    /// <summary>
    /// Gets the external customer reference with denormalized data.
    /// </summary>
    public ExternalIdentity Customer { get; private set; }

    /// <summary>
    /// Gets the external branch reference where the sale was made.
    /// </summary>
    public ExternalIdentity Branch { get; private set; }

    /// <summary>
    /// Gets the total sale amount (sum of all items after discounts).
    /// </summary>
    public Money TotalAmount { get; private set; }

    /// <summary>
    /// Gets the status of the sale (Active or Cancelled).
    /// </summary>
    public SaleStatus Status { get; private set; }

    /// <summary>
    /// Gets the read-only collection of sale items.
    /// </summary>
    public IReadOnlyList<SaleItem> Items => _items.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the Sale class.
    /// </summary>
    private Sale() { }

    /// <summary>
    /// Creates a new Sale with the specified parameters.
    /// </summary>
    /// <param name="saleNumber">The sale number.</param>
    /// <param name="saleDate">The date of the sale.</param>
    /// <param name="customer">The external customer reference.</param>
    /// <param name="branch">The external branch reference.</param>
    /// <returns>A new Sale instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when parameters are null.</exception>
    /// <exception cref="ArgumentException">Thrown when parameters are invalid.</exception>
    public static Sale Create(
        string saleNumber,
        DateTime saleDate,
        ExternalIdentity customer,
        ExternalIdentity branch)
    {
        if (string.IsNullOrWhiteSpace(saleNumber))
            throw new ArgumentException("Sale number cannot be null or empty.", nameof(saleNumber));

        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        if (branch == null)
            throw new ArgumentNullException(nameof(branch));

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            SaleNumber = saleNumber.Trim(),
            SaleDate = saleDate,
            Customer = customer,
            Branch = branch,
            Status = SaleStatus.Active,
            TotalAmount = new Money(0)
        };

        sale.RaiseDomainEvent(new SaleCreatedEvent(sale));

        return sale;
    }

    /// <summary>
    /// Adds a product item to the sale.
    /// </summary>
    /// <param name="product">The external product reference.</param>
    /// <param name="quantity">The quantity of items.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <exception cref="ArgumentNullException">Thrown when parameters are null.</exception>
    public void AddItem(ExternalIdentity product, uint quantity, Money unitPrice)
    {
        var item = SaleItem.Create(product, quantity, unitPrice);
        _items.Add(item);
        RecalculateTotalAmount();
    }

    /// <summary>
    /// Removes an item from the sale.
    /// </summary>
    /// <param name="itemId">The ID of the item to remove.</param>
    /// <exception cref="InvalidOperationException">Thrown when item is not found.</exception>
    public void RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(x => x.Id == itemId);
        if (item == null)
            throw new InvalidOperationException($"Item with ID {itemId} not found in sale.");

        _items.Remove(item);
        RecalculateTotalAmount();
    }

    /// <summary>
    /// Updates the quantity of an existing item.
    /// </summary>
    /// <param name="itemId">The ID of the item to update.</param>
    /// <param name="newQuantity">The new quantity.</param>
    /// <exception cref="InvalidOperationException">Thrown when item is not found.</exception>
    public void UpdateItemQuantity(Guid itemId, uint newQuantity)
    {
        var item = _items.FirstOrDefault(x => x.Id == itemId);
        if (item == null)
            throw new InvalidOperationException($"Item with ID {itemId} not found in sale.");

        item.UpdateQuantity(newQuantity);
        RecalculateTotalAmount();
        RaiseDomainEvent(new SaleModifiedEvent(this));
    }

    /// <summary>
    /// Cancels a specific item in the sale.
    /// </summary>
    /// <param name="itemId">The ID of the item to cancel.</param>
    /// <exception cref="InvalidOperationException">Thrown when item is not found.</exception>
    public void CancelItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(x => x.Id == itemId);
        if (item == null)
            throw new InvalidOperationException($"Item with ID {itemId} not found in sale.");

        item.Cancel();
        RecalculateTotalAmount();
        RaiseDomainEvent(new ItemCancelledEvent(this, itemId));
    }

    /// <summary>
    /// Cancels the entire sale.
    /// </summary>
    public void Cancel()
    {
        Status = SaleStatus.Cancelled;
        foreach (var item in _items.Where(x => x.Status == ItemStatus.Active))
        {
            item.Cancel();
        }
        RaiseDomainEvent(new SaleCancelledEvent(this));
    }

    /// <summary>
    /// Recalculates the total sale amount based on all active items.
    /// </summary>
    private void RecalculateTotalAmount()
    {
        var total = _items
            .Where(x => x.Status == ItemStatus.Active)
            .Aggregate(
                new Money(0),
                (acc, item) => acc + item.TotalAmount);

        TotalAmount = total;
    }

    /// <summary>
    /// Gets the total number of active items in the sale.
    /// </summary>
    public int GetActiveItemCount() => _items.Count(x => x.Status == ItemStatus.Active);

    /// <summary>
    /// Checks if the sale can be cancelled.
    /// </summary>
    public bool CanBeCancelled => Status == SaleStatus.Active;

    /// <summary>
    /// Gets the count of items by status.
    /// </summary>
    public (int Active, int Cancelled) GetItemCounts()
    {
        var active = _items.Count(x => x.Status == ItemStatus.Active);
        var cancelled = _items.Count(x => x.Status == ItemStatus.Cancelled);
        return (active, cancelled);
    }

    // Adiciona o método Modify à classe Sale para corrigir o erro CS1061.
    public void Modify(string? customerName, string? branchName, string reason)
    {
        if (!string.IsNullOrWhiteSpace(customerName) && Customer != null)
            Customer = new ExternalIdentity(Customer.ExternalId, customerName);

        if (!string.IsNullOrWhiteSpace(branchName) && Branch != null)
            Branch = new ExternalIdentity(Branch.ExternalId, branchName);

        // O campo 'reason' pode ser usado para registrar um motivo de alteração, 
        // implementar conforme necessário (ex: adicionar log, evento de domínio, etc).
        // Exemplo: RaiseDomainEvent(new SaleModifiedDomainEvent(Id, reason));
    }
}