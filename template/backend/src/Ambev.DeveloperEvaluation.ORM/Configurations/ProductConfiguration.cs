using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Configurations;

/// <summary>
/// Entity Framework Core configuration for the Product entity
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <summary>
    /// Configures the Product entity
    /// </summary>
    /// <param name="builder">The entity builder</param>
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        // CORREÇÃO: Remover UseIdentityColumn() para Guid
        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnType("character varying(255)");

        builder.Property(p => p.Price)
            .IsRequired()
            .HasColumnType("numeric(18,2)");

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(1000)
            .HasColumnType("text");

        builder.Property(p => p.Category)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("character varying(100)");

        builder.Property(p => p.Image)
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnType("character varying(500)");

        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(p => p.UpdatedAt)
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Configurar OwnsOne para ProductRating
        builder.OwnsOne(p => p.Rating, rating =>
        {
            rating.Property(r => r.Rate)
                .HasColumnType("numeric(3,1)")
                .HasColumnName("RatingRate");

            rating.Property(r => r.Count)
                .HasColumnType("integer")
                .HasColumnName("RatingCount");
        });

        // Índices
        builder.HasIndex(p => p.Category)
            .HasDatabaseName("IX_Products_Category");

        builder.HasIndex(p => p.Title)
            .HasDatabaseName("IX_Products_Title");
    }
}


//using Ambev.DeveloperEvaluation.Domain.Entities;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace Ambev.DeveloperEvaluation.ORM.Configurations;

///// <summary>
///// Entity Framework Core configuration for the Product entity
///// </summary>
//public class ProductConfiguration : IEntityTypeConfiguration<Product>
//{
//    /// <summary>
//    /// Configures the Product entity
//    /// </summary>
//    /// <param name="builder">The entity builder</param>
//    public void Configure(EntityTypeBuilder<Product> builder)
//    {
//        builder.ToTable("Products");

//        builder.HasKey(p => p.Id);

//        builder.Property(p => p.Id)
//            .ValueGeneratedOnAdd()
//            .UseIdentityColumn();

//        builder.Property(p => p.Title)
//            .IsRequired()
//            .HasMaxLength(255)
//            .HasColumnType("character varying(255)");

//        builder.Property(p => p.Price)
//            .IsRequired()
//            .HasColumnType("numeric(18,2)");

//        builder.Property(p => p.Description)
//            .IsRequired()
//            .HasMaxLength(1000)
//            .HasColumnType("text");

//        builder.Property(p => p.Category)
//            .IsRequired()
//            .HasMaxLength(100)
//            .HasColumnType("character varying(100)");

//        builder.Property(p => p.Image)
//            .IsRequired()
//            .HasMaxLength(500)
//            .HasColumnType("character varying(500)");

//        builder.Property(p => p.CreatedAt)
//            .IsRequired()
//            .HasColumnType("timestamp with time zone")
//            .HasDefaultValueSql("CURRENT_TIMESTAMP");

//        builder.Property(p => p.UpdatedAt)
//            .IsRequired()
//            .HasColumnType("timestamp with time zone")
//            .HasDefaultValueSql("CURRENT_TIMESTAMP");

//        // Configurar OwnsOne para ProductRating
//        builder.OwnsOne(p => p.Rating, rating =>
//        {
//            rating.Property(r => r.Rate)
//                .HasColumnType("numeric(3,1)")
//                .HasColumnName("RatingRate");

//            rating.Property(r => r.Count)
//                .HasColumnType("integer")
//                .HasColumnName("RatingCount");
//        });

//        // Índices
//        builder.HasIndex(p => p.Category)
//            .HasDatabaseName("IX_Products_Category");

//        builder.HasIndex(p => p.Title)
//            .HasDatabaseName("IX_Products_Title");
//    }
//}