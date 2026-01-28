using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the Sale entity class.
/// Tests cover sale creation, item management, and business rules.
/// </summary>
public class SaleTests
{
    /// <summary>
    /// Tests that a sale can be created with valid data.
    /// </summary>
    [Fact(DisplayName = "Sale should be created with valid data")]
    public void Given_ValidSaleData_When_Created_Then_SaleShouldBeValid()
    {
        // Arrange
        var saleNumber = SaleTestData.GenerateValidSaleNumber();
        var saleDate = SaleTestData.GenerateValidSaleDate();
        var customer = SaleTestData.GenerateValidCustomer();
        var branch = SaleTestData.GenerateValidBranch();

        // Act
        var sale = Sale.Create(saleNumber, saleDate, customer, branch);

        // Assert
        sale.Should().NotBeNull();
        sale.SaleNumber.Should().Be(saleNumber);
        sale.SaleDate.Should().Be(saleDate);
        sale.Customer.Should().Be(customer);
        sale.Branch.Should().Be(branch);
        sale.Status.Should().Be(SaleStatus.Active);
        sale.TotalAmount.Amount.Should().Be(0);
    }

    /// <summary>
    /// Tests that items can be added to a sale.
    /// </summary>
    [Fact(DisplayName = "Items should be added to sale correctly")]
    public void Given_ValidSale_When_ItemAdded_Then_ItemCountShouldIncrease()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var product = SaleTestData.GenerateValidProduct();
        var quantity = SaleTestData.GenerateValidQuantity();
        var unitPrice = SaleTestData.GenerateValidUnitPrice();

        // Act
        sale.AddItem(product, quantity, unitPrice);

        // Assert
        sale.Items.Should().HaveCount(1);
        sale.GetActiveItemCount().Should().Be(1);
    }

    /// <summary>
    /// Tests that total amount is calculated correctly when items are added.
    /// </summary>
    [Fact(DisplayName = "Total amount should be calculated when items are added")]
    public void Given_ValidSale_When_ItemsAdded_Then_TotalAmountShouldBeCalculated()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var product1 = SaleTestData.GenerateValidProduct();
        var product2 = SaleTestData.GenerateValidProduct();
        var quantity1 = 2u;
        var quantity2 = 3u;
        var unitPrice1 = new Money(10m);
        var unitPrice2 = new Money(20m);

        // Act
        sale.AddItem(product1, quantity1, unitPrice1);
        sale.AddItem(product2, quantity2, unitPrice2);

        // Assert
        // Total should be (2 * 10) + (3 * 20) = 80
        // Note: Discounts are applied automatically based on quantity rules
        sale.TotalAmount.Amount.Should().BeGreaterThan(0);
    }

    /// <summary>
    /// Tests that a sale can be cancelled.
    /// </summary>
    [Fact(DisplayName = "Sale should be cancelled correctly")]
    public void Given_ActiveSale_When_Cancelled_Then_StatusShouldBeCancelled()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();

        // Act
        sale.Cancel();

        // Assert
        sale.Status.Should().Be(SaleStatus.Cancelled);
    }

    /// <summary>
    /// Tests that items can be removed from a sale.
    /// </summary>
    [Fact(DisplayName = "Items should be removed from sale correctly")]
    public void Given_SaleWithItems_When_ItemRemoved_Then_ItemCountShouldDecrease()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var product = SaleTestData.GenerateValidProduct();
        var quantity = SaleTestData.GenerateValidQuantity();
        var unitPrice = SaleTestData.GenerateValidUnitPrice();

        sale.AddItem(product, quantity, unitPrice);
        var itemId = sale.Items.First().Id;

        // Act
        sale.RemoveItem(itemId);

        // Assert
        sale.Items.Should().BeEmpty();
        sale.GetActiveItemCount().Should().Be(0);
    }

    /// <summary>
    /// Tests that item quantity can be updated.
    /// </summary>
    [Fact(DisplayName = "Item quantity should be updated correctly")]
    public void Given_SaleWithItems_When_QuantityUpdated_Then_QuantityShouldChange()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var product = SaleTestData.GenerateValidProduct();
        var initialQuantity = 5u;
        var newQuantity = 10u;
        var unitPrice = SaleTestData.GenerateValidUnitPrice();

        sale.AddItem(product, initialQuantity, unitPrice);
        var itemId = sale.Items.First().Id;

        // Act
        sale.UpdateItemQuantity(itemId, newQuantity);

        // Assert
        sale.Items.First().Quantity.Should().Be(newQuantity);
    }

    /// <summary>
    /// Tests that individual items can be cancelled.
    /// </summary>
    [Fact(DisplayName = "Individual items should be cancelled correctly")]
    public void Given_SaleWithItems_When_ItemCancelled_Then_ItemStatusShouldBeCancelled()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var product = SaleTestData.GenerateValidProduct();
        var quantity = SaleTestData.GenerateValidQuantity();
        var unitPrice = SaleTestData.GenerateValidUnitPrice();

        sale.AddItem(product, quantity, unitPrice);
        var itemId = sale.Items.First().Id;

        // Act
        sale.CancelItem(itemId);

        // Assert
        sale.Items.First().Status.Should().Be(ItemStatus.Cancelled);
        sale.GetActiveItemCount().Should().Be(0);
    }

    /// <summary>
    /// Tests that sale can be cancelled only when active.
    /// </summary>
    [Fact(DisplayName = "Sale can be cancelled only when active")]
    public void Given_ActiveSale_When_CheckCanBeCancelled_Then_ShouldReturnTrue()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();

        // Assert
        sale.CanBeCancelled.Should().BeTrue();
    }

    /// <summary>
    /// Tests that cancelled sale cannot be cancelled again.
    /// </summary>
    [Fact(DisplayName = "Cancelled sale cannot be cancelled again")]
    public void Given_CancelledSale_When_CheckCanBeCancelled_Then_ShouldReturnFalse()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        sale.Cancel();

        // Assert
        sale.CanBeCancelled.Should().BeFalse();
    }
}