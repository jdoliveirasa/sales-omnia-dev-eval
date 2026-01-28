using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelItem;

/// <summary>
/// AutoMapper profile for CancelItem operation.
/// </summary>
public class CancelItemProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for CancelItem operation.
    /// </summary>
    public CancelItemProfile()
    {
        CreateMap<Sale, CancelItemResult>()
            .ForMember(dest => dest.NewTotalAmount, opt => opt.MapFrom(src => src.TotalAmount.Amount))
            .ForMember(dest => dest.Message, opt => opt.MapFrom(src => "Item cancelled successfully."));
    }
}