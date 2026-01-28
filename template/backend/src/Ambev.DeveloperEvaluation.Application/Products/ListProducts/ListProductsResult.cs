namespace Ambev.DeveloperEvaluation.Application.Products.ListProducts;

/// <summary>
/// Result of retrieving a list of products
/// </summary>
public class ListProductsResult
{
    /// <summary>
    /// List of products
    /// </summary>
    public List<ProductDto> Data { get; set; } = new();

    /// <summary>
    /// Total number of items
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Current page number
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages { get; set; }
}

/// <summary>
/// Product data transfer object
/// </summary>
public class ProductDto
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
    public ProductRatingDto? Rating { get; set; }
}

/// <summary>
/// Product rating DTO
/// </summary>
public class ProductRatingDto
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

//namespace Ambev.DeveloperEvaluation.Application.Products.ListProducts;

///// <summary>
///// Result of retrieving a list of products
///// </summary>
//public class ListProductsResult
//{
//    /// <summary>
//    /// List of products
//    /// </summary>
//    public List<ProductDto> Data { get; set; } = new();

//    /// <summary>
//    /// Total number of items
//    /// </summary>
//    public int TotalItems { get; set; }

//    /// <summary>
//    /// Current page number
//    /// </summary>
//    public int CurrentPage { get; set; }

//    /// <summary>
//    /// Total number of pages
//    /// </summary>
//    public int TotalPages { get; set; }
//}

///// <summary>
///// Product data transfer object
///// </summary>
//public class ProductDto
//{
//    /// <summary>
//    /// Product ID
//    /// </summary>
//    public int Id { get; set; }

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
//    public ProductRatingDto? Rating { get; set; }
//}

///// <summary>
///// Product rating DTO
///// </summary>
//public class ProductRatingDto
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