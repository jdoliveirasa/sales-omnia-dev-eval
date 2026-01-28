using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
using Ambev.DeveloperEvaluation.Application.Carts.GetCart;
using Ambev.DeveloperEvaluation.Application.Carts.ListCarts;
using Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.ListCarts;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts;

/// <summary>
/// AutoMapper profile for Cart mappings
/// </summary>
public class CartMappingProfile : Profile
{
    public CartMappingProfile()
    {
        // CreateCart mappings
        CreateMap<CreateCartRequest, CreateCartCommand>();
        CreateMap<CartProductRequest, CartProductCommand>();
        CreateMap<CreateCartResult, CreateCartResponse>();
        CreateMap<CartProductResult, CartProductResponse>();

        // GetCart mappings
        CreateMap<GetCartResult, GetCartResponse>();
        CreateMap<CartItemDto, GetCartProductResponse>();

        // ListCarts mappings
        CreateMap<ListCartsResult, ListCartsResponse>();
        CreateMap<CartDto, CartItemResponse>();

        // UpdateCart mappings - ADICIONADO AGORA!
        CreateMap<UpdateCartRequest, UpdateCartCommand>();
        CreateMap<UpdateCartProductRequest, UpdateCartProductCommand>();
        CreateMap<UpdateCartResult, UpdateCartResponse>();
        CreateMap<UpdateCartItemResult, UpdateCartProductResponse>();
    }
}