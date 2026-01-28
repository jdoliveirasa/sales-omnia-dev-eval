using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSaleById;

/// <summary>
/// AutoMapper profile for GetSaleById operation.
/// </summary>
public class GetSaleByIdProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for GetSaleById operation.
    /// </summary>
    public GetSaleByIdProfile()
    {
        CreateMap<Sale, GetSaleByIdResult>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.Customer.ExternalId))
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.Description))
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.Branch.ExternalId))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Description))
            .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount.Amount))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

        CreateMap<SaleItem, GetSaleItemResult>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product.ExternalId))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Description))
            .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice.Amount))
            .ForMember(dest => dest.DiscountPercentage, opt => opt.MapFrom(src => src.Discount.Percentage))
            .ForMember(dest => dest.DiscountAmount, opt => opt.MapFrom(src => src.Discount.CalculateDiscountAmount(src.UnitPrice).Amount))
            .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount.Amount));
    }
}