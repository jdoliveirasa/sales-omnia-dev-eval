using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Provides methods for generating test data for Sale entity using the Bogus library.
/// This class centralizes all test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class SaleTestData
{
    private static readonly Faker _faker = new Faker();

    /// <summary>
    /// Generates a valid Sale entity with randomized data.
    /// The generated sale will have all properties populated with valid values
    /// that meet the system's validation requirements.
    /// </summary>
    /// <returns>A valid Sale entity with randomly generated data.</returns>
    public static Sale GenerateValidSale()
    {
        var saleNumber = GenerateValidSaleNumber();
        var saleDate = GenerateValidSaleDate();
        var customer = GenerateValidCustomer();
        var branch = GenerateValidBranch();

        return Sale.Create(saleNumber, saleDate, customer, branch);
    }

    /// <summary>
    /// Generates a valid sale number.
    /// The generated number will be a unique alphanumeric string.
    /// </summary>
    /// <returns>A valid sale number.</returns>
    public static string GenerateValidSaleNumber()
    {
        return $"SALE-{_faker.Random.Number(10000, 99999)}";
    }

    /// <summary>
    /// Generates a valid sale date.
    /// The generated date will be within the last 30 days.
    /// </summary>
    /// <returns>A valid sale date.</returns>
    public static DateTime GenerateValidSaleDate()
    {
        return _faker.Date.Recent(30);
    }

    /// <summary>
    /// Generates a valid customer external identity.
    /// </summary>
    /// <returns>A valid ExternalIdentity for customer.</returns>
    public static ExternalIdentity GenerateValidCustomer()
    {
        return new ExternalIdentity(
            Guid.NewGuid(),
            _faker.Person.FullName
        );
    }

    /// <summary>
    /// Generates a valid branch external identity.
    /// </summary>
    /// <returns>A valid ExternalIdentity for branch.</returns>
    public static ExternalIdentity GenerateValidBranch()
    {
        return new ExternalIdentity(
            Guid.NewGuid(),
            $"Branch {_faker.Address.City()}"
        );
    }

    /// <summary>
    /// Generates a valid product external identity.
    /// </summary>
    /// <returns>A valid ExternalIdentity for product.</returns>
    public static ExternalIdentity GenerateValidProduct()
    {
        return new ExternalIdentity(
            Guid.NewGuid(),
            _faker.Commerce.ProductName()
        );
    }

    /// <summary>
    /// Generates a valid quantity for sale items.
    /// The maximum quantity is 20 due to business rule constraints.
    /// </summary>
    /// <returns>A valid quantity between 1 and 20.</returns>
    public static uint GenerateValidQuantity()
    {
        return (uint)_faker.Random.Number(1, 20);
    }

    /// <summary>
    /// Generates a valid unit price for sale items.
    /// </summary>
    /// <returns>A valid Money object with price between 1 and 1000.</returns>
    public static Money GenerateValidUnitPrice()
    {
        return new Money(_faker.Random.Decimal(1, 1000));
    }
}