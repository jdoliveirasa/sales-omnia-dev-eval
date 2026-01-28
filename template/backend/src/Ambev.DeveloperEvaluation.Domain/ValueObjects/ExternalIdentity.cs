namespace Ambev.DeveloperEvaluation.Domain.ValueObjects;

/// <summary>
/// Represents an external identity reference with denormalized information.
/// Used for referencing entities from other domains in DDD.
/// </summary>
public sealed class ExternalIdentity : IEquatable<ExternalIdentity>
{
    /// <summary>
    /// Gets the external entity ID.
    /// </summary>
    public Guid ExternalId { get; private set; }

    /// <summary>
    /// Gets the denormalized name/description of the entity.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// Private parameterless constructor for EF Core.
    /// </summary>
    private ExternalIdentity() { }

    /// <summary>
    /// Initializes a new instance of the ExternalIdentity class.
    /// </summary>
    /// <param name="externalId">The external entity ID.</param>
    /// <param name="description">The denormalized name/description.</param>
    /// <exception cref="ArgumentNullException">Thrown when parameters are null.</exception>
    /// <exception cref="ArgumentException">Thrown when name is empty.</exception>
    public ExternalIdentity(Guid externalId, string description)
    {
        if (externalId == Guid.Empty)
            throw new ArgumentException("Id cannot be empty.", nameof(externalId));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Name cannot be null or empty.", nameof(description));

        ExternalId = externalId;
        Description = description.Trim();
    }

    public override bool Equals(object? obj) => Equals(obj as ExternalIdentity);

    public bool Equals(ExternalIdentity? other)
    {
        return other != null && ExternalId == other.ExternalId && Description == other.Description;
    }

    public override int GetHashCode() => HashCode.Combine(ExternalId, Description);

    public override string ToString() => $"{Description} ({ExternalId:N})";
}