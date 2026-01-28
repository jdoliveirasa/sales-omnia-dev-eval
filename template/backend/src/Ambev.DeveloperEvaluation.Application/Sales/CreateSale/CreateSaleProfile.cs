using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;

namespace Ambev.DeveloperEvaluation.Application.Sales.CreateSale;

/// <summary>
/// AutoMapper profile for CreateSale operation.
/// </summary>
public class CreateSaleProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for CreateSale operation.
    /// </summary>
    public CreateSaleProfile()
    {
        CreateMap<CreateSaleCommand, Sale>()
            .ConstructUsing((cmd, context) =>
                Sale.Create(
                    cmd.SaleNumber,
                    cmd.SaleDate,
                    new ExternalIdentity(cmd.CustomerId, cmd.CustomerName),
                    new ExternalIdentity(cmd.BranchId, cmd.BranchName)
                )
            );

        CreateMap<Sale, CreateSaleResult>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.Customer.ExternalId))
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.Description))
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.Branch.ExternalId))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Description))
            .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount.Amount))
            .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.Items.Count));
    }
}