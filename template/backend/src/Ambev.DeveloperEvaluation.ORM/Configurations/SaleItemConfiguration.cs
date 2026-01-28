using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Configurations;

/// <summary>
/// Entity Framework Core configuration for the SaleItem entity
/// </summary>
public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.ToTable("SaleItems");

        builder.HasKey(si => si.Id);

        builder.Property(si => si.Id)
            .ValueGeneratedOnAdd();

        builder.Property(si => si.Quantity)
            .IsRequired()
            .HasColumnType("integer");

        builder.Property(si => si.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        // Foreign key to Sale (implicit via EF Core convention)
        builder.Property<Guid>("SaleId")
            .IsRequired();

        // Configure Product as owned entity (Value Object)
        builder.OwnsOne(si => si.Product, product =>
        {
            product.Property(p => p.ExternalId)
                .IsRequired()
                .HasColumnName("ProductId")
                .HasColumnType("uuid");

            product.Property(p => p.Description)
                .IsRequired()
                .HasColumnName("ProductName")
                .HasMaxLength(500)
                .HasColumnType("character varying(500)");
        });

        // Configure UnitPrice as owned entity (Value Object)
        builder.OwnsOne(si => si.UnitPrice, unitPrice =>
        {
            unitPrice.Property(m => m.Amount)
                .IsRequired()
                .HasColumnName("UnitPrice")
                .HasColumnType("numeric(18,2)");
        });

        // Configure TotalAmount as owned entity (Value Object)
        builder.OwnsOne(si => si.TotalAmount, totalAmount =>
        {
            totalAmount.Property(m => m.Amount)
                .IsRequired()
                .HasColumnName("TotalAmount")
                .HasColumnType("numeric(18,2)");
        });

        // Configure Discount as owned entity (Value Object)
        builder.OwnsOne(si => si.Discount, discount =>
        {
            discount.Property(d => d.Percentage)
                .IsRequired()
                .HasColumnName("DiscountPercentage")
                .HasColumnType("numeric(5,2)");
        });

        // Indexes
        builder.HasIndex("SaleId")
            .HasDatabaseName("IX_SaleItems_SaleId");

        builder.HasIndex(si => si.Status)
            .HasDatabaseName("IX_SaleItems_Status");
    }
}

//using Ambev.DeveloperEvaluation.Domain.Entities;
//using Ambev.DeveloperEvaluation.Domain.Enums;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace Ambev.DeveloperEvaluation.ORM.Configurations;

///// <summary>
///// Entity Framework Core configuration for the SaleItem entity
///// </summary>
//public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
//{
//    public void Configure(EntityTypeBuilder<SaleItem> builder)
//    {
//        builder.ToTable("SaleItems");

//        builder.HasKey(si => si.Id);

//        builder.Property(si => si.Id)
//            .ValueGeneratedOnAdd();

//        builder.Property(si => si.Quantity)
//            .IsRequired()
//            .HasColumnType("integer");

//        builder.Property(si => si.Status)
//            .IsRequired()
//            .HasConversion<string>()
//            .HasMaxLength(20);

//        // Configure ExternalIdentity as owned entity
//        builder.OwnsOne(si => si.Product, product =>
//        {
//            product.Property(p => p.ExternalId)
//                .IsRequired()
//                .HasColumnName("ProductExternalId")
//                .HasColumnType("uuid");

//            product.Property(p => p.Description)
//                .IsRequired()
//                .HasColumnName("ProductDescription")
//                .HasMaxLength(500);
//        });

//        // Configure Money (UnitPrice) as owned entity
//        builder.OwnsOne(si => si.UnitPrice, unitPrice =>
//        {
//            unitPrice.Property(m => m.Amount)
//                .IsRequired()
//                .HasColumnName("UnitPrice")
//                .HasColumnType("numeric(18,2)");
//        });

//        // Configure Money (TotalAmount) as owned entity
//        builder.OwnsOne(si => si.TotalAmount, totalAmount =>
//        {
//            totalAmount.Property(m => m.Amount)
//                .IsRequired()
//                .HasColumnName("TotalAmount")
//                .HasColumnType("numeric(18,2)");
//        });

//        // Configure Discount as owned entity
//        builder.OwnsOne(si => si.Discount, discount =>
//        {
//            discount.Property(d => d.Percentage)
//                .IsRequired()
//                .HasColumnName("DiscountPercentage")
//                .HasColumnType("numeric(5,2)");
//        });
//    }
//}