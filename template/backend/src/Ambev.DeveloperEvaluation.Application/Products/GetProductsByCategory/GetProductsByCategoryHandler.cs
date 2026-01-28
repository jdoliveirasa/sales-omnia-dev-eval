using AutoMapper;
using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Application.Products.ListProducts;

namespace Ambev.DeveloperEvaluation.Application.Products.GetProductsByCategory;

public class GetProductsByCategoryHandler : IRequestHandler<GetProductsByCategoryCommand, ListProductsResult>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductsByCategoryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<ListProductsResult> Handle(GetProductsByCategoryCommand request, CancellationToken cancellationToken)
    {
        var pagedProducts = await _productRepository.GetAllPaginatedAsync(
            request.Page,
            request.Size,
            request.Order,
            cancellationToken);

        var filteredItems = pagedProducts.Items
            .Where(p => p.Category == request.Category)
            .ToList();

        return new ListProductsResult
        {
            Data = _mapper.Map<List<ProductDto>>(filteredItems),
            TotalItems = filteredItems.Count,
            CurrentPage = pagedProducts.CurrentPage,
            TotalPages = pagedProducts.TotalPages
        };
    }
}