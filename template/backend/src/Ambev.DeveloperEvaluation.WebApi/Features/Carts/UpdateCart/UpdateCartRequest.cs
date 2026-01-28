using System.ComponentModel.DataAnnotations;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;

/// <summary>
/// Request model for updating a cart
/// </summary>
public class UpdateCartRequest
{
    /// <summary>
    /// User ID
    /// </summary>
    [Required(ErrorMessage = "User ID is required")]
    public Guid UserId { get; set; }

    /// <summary>
    /// Cart date
    /// </summary>
    [Required(ErrorMessage = "Date is required")]
    public DateTime Date { get; set; }

    /// <summary>
    /// Products in the cart
    /// </summary>
    [Required(ErrorMessage = "Products are required")]
    [MinLength(1, ErrorMessage = "At least one product is required")]
    public List<UpdateCartProductRequest> Products { get; set; } = new();
}

/// <summary>
/// Cart product update request model
/// </summary>
public class UpdateCartProductRequest
{
    /// <summary>
    /// Product ID
    /// </summary>
    [Required(ErrorMessage = "Product ID is required")]
    public Guid ProductId { get; set; }

    /// <summary>
    /// Product quantity
    /// </summary>
    [Required(ErrorMessage = "Quantity is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
    public int Quantity { get; set; }
}

//using System.ComponentModel.DataAnnotations;

//namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;

///// <summary>
///// Request model for updating a cart
///// </summary>
//public class UpdateCartRequest
//{
//    /// <summary>
//    /// User ID
//    /// </summary>
//    [Required(ErrorMessage = "User ID is required")]
//    public int UserId { get; set; }

//    /// <summary>
//    /// Cart date
//    /// </summary>
//    [Required(ErrorMessage = "Date is required")]
//    public DateTime Date { get; set; }

//    /// <summary>
//    /// Products in the cart
//    /// </summary>
//    [Required(ErrorMessage = "Products are required")]
//    [MinLength(1, ErrorMessage = "At least one product is required")]
//    public List<UpdateCartProductRequest> Products { get; set; } = new();
//}

///// <summary>
///// Cart product update request model
///// </summary>
//public class UpdateCartProductRequest
//{
//    /// <summary>
//    /// Product ID
//    /// </summary>
//    [Required(ErrorMessage = "Product ID is required")]
//    public int ProductId { get; set; }

//    /// <summary>
//    /// Product quantity
//    /// </summary>
//    [Required(ErrorMessage = "Quantity is required")]
//    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
//    public int Quantity { get; set; }
//}