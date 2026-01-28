using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;

/// <summary>
/// Command for updating a product
/// </summary>
public class UpdateProductCommand : IRequest<UpdateProductResult>
{
    /// <summary>
    /// Product ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Product title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Product price
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Product description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Product category
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Product image URL
    /// </summary>
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// Product rating
    /// </summary>
    public UpdateProductRatingCommand? Rating { get; set; }
}

/// <summary>
/// Product rating command model
/// </summary>
public class UpdateProductRatingCommand
{
    /// <summary>
    /// Rating value
    /// </summary>
    public decimal Rate { get; set; }

    /// <summary>
    /// Number of ratings
    /// </summary>
    public int Count { get; set; }
}

//using MediatR;

//namespace Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;

///// <summary>
///// Command for updating a product
///// </summary>
//public class UpdateProductCommand : IRequest<UpdateProductResult>
//{
//    /// <summary>
//    /// Product ID
//    /// </summary>
//    public Guid Id { get; set; }

//    /// <summary>
//    /// Product title
//    /// </summary>
//    public string Title { get; set; } = string.Empty;

//    /// <summary>
//    /// Product price
//    /// </summary>
//    public decimal Price { get; set; }

//    /// <summary>
//    /// Product description
//    /// </summary>
//    public string Description { get; set; } = string.Empty;

//    /// <summary>
//    /// Product category
//    /// </summary>
//    public string Category { get; set; } = string.Empty;

//    /// <summary>
//    /// Product image URL
//    /// </summary>
//    public string Image { get; set; } = string.Empty;

//    /// <summary>
//    /// Product rating
//    /// </summary>
//    public UpdateProductRatingCommand? Rating { get; set; }
//}

///// <summary>
///// Product rating command model
///// </summary>
//public class UpdateProductRatingCommand
//{
//    /// <summary>
//    /// Rating value
//    /// </summary>
//    public decimal Rate { get; set; }

//    /// <summary>
//    /// Number of ratings
//    /// </summary>
//    public int Count { get; set; }
//}