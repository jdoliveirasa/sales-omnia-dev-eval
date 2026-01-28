namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Base class for aggregate root entities in the domain.
/// </summary>
public abstract class AggregateRoot
{
    private List<object> _domainEvents = new();

    /// <summary>
    /// Gets the unique identifier for this aggregate.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Gets the collection of domain events raised by this aggregate.
    /// </summary>
    public IReadOnlyList<object> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Raises a domain event.
    /// </summary>
    /// <param name="domainEvent">The event to raise.</param>
    protected void RaiseDomainEvent(object domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Clears all domain events.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}