using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Configurations;

/// <summary>
/// Entity Framework Core configuration for the Sale entity
/// </summary>
public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("Sales");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedOnAdd();

        builder.Property(s => s.SaleNumber)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnType("character varying(50)");

        builder.Property(s => s.SaleDate)
            .IsRequired()
            .HasColumnType("timestamp with time zone");

        builder.Property(s => s.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        // Configure Customer as owned entity (Value Object)
        builder.OwnsOne(s => s.Customer, customer =>
        {
            customer.Property(c => c.ExternalId)
                .IsRequired()
                .HasColumnName("CustomerId")
                .HasColumnType("uuid");

            customer.Property(c => c.Description)
                .IsRequired()
                .HasColumnName("CustomerName")
                .HasMaxLength(500)
                .HasColumnType("character varying(500)");
        });

        // Configure Branch as owned entity (Value Object)
        builder.OwnsOne(s => s.Branch, branch =>
        {
            branch.Property(b => b.ExternalId)
                .IsRequired()
                .HasColumnName("BranchId")
                .HasColumnType("uuid");

            branch.Property(b => b.Description)
                .IsRequired()
                .HasColumnName("BranchName")
                .HasMaxLength(500)
                .HasColumnType("character varying(500)");
        });

        // Configure TotalAmount as owned entity (Value Object)
        builder.OwnsOne(s => s.TotalAmount, totalAmount =>
        {
            totalAmount.Property(m => m.Amount)
                .IsRequired()
                .HasColumnName("TotalAmount")
                .HasColumnType("numeric(18,2)");
        });

        // Configure Items collection
        builder.HasMany<SaleItem>("_items")
            .WithOne()
            .HasForeignKey("SaleId")
            .OnDelete(DeleteBehavior.Cascade);

        // Ignore navigation property (it's a backing field)
        builder.Ignore(s => s.Items);

        // Ignore domain events
        builder.Ignore(s => s.DomainEvents);

        // Indexes
        builder.HasIndex(s => s.SaleNumber)
            .IsUnique()
            .HasDatabaseName("IX_Sales_SaleNumber");

        builder.HasIndex(s => s.SaleDate)
            .HasDatabaseName("IX_Sales_SaleDate");

        builder.HasIndex(s => s.Status)
            .HasDatabaseName("IX_Sales_Status");
    }
}