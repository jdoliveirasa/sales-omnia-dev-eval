
using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;
using Ambev.DeveloperEvaluation.Application.Products.ListProducts;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProducts;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products;

/// <summary>
/// Centralized AutoMapper profile for all Product-related mappings
/// </summary>
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        // CreateProduct mappings
        CreateMap<CreateProductRequest, CreateProductCommand>();
        CreateMap<CreateProductRatingRequest, CreateProductRatingCommand>();
        CreateMap<CreateProductResult, CreateProductResponse>();
        CreateMap<CreateProductRatingResult, CreateProductRatingResponse>();

        // GetProduct mappings
        CreateMap<GetProductResult, GetProductResponse>();
        CreateMap<GetProductRatingResult, GetProductRatingResponse>();

        // UpdateProduct mappings
        CreateMap<UpdateProductRequest, UpdateProductCommand>();
        CreateMap<UpdateProductRatingRequest, UpdateProductRatingCommand>();
        CreateMap<UpdateProductResult, UpdateProductResponse>();
        CreateMap<UpdateProductRatingResult, UpdateProductRatingResponse>();

        // ListProducts mappings
        CreateMap<ListProductsResult, ListProductsResponse>();
        CreateMap<ProductDto, ProductItemResponse>();
    }
}