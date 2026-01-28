using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Ambev.DeveloperEvaluation.Application.Products.ListProducts;
using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;

namespace Ambev.DeveloperEvaluation.Application.Products.CreateProduct;

/// <summary>
/// Profile for mapping CreateProduct command objects
/// </summary>
public class CreateProductProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for CreateProduct
    /// </summary>
    public CreateProductProfile()
    {
        // Mapeamentos para CreateProduct
        CreateMap<CreateProductCommand, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        CreateMap<CreateProductRatingCommand, ProductRating>();

        CreateMap<Product, CreateProductResult>();
        CreateMap<ProductRating, CreateProductRatingResult>();

        // Mapeamentos para ListProducts
        CreateMap<Product, ProductDto>();
        CreateMap<ProductRating, ProductRatingDto>();

        // Mapeamentos para GetProduct
        CreateMap<Product, GetProductResult>();
        CreateMap<ProductRating, GetProductRatingResult>();

        // Mapeamentos para UpdateProduct
        CreateMap<UpdateProductCommand, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        CreateMap<UpdateProductRatingCommand, ProductRating>();

        CreateMap<Product, UpdateProductResult>();
        CreateMap<ProductRating, UpdateProductRatingResult>();
    }
}