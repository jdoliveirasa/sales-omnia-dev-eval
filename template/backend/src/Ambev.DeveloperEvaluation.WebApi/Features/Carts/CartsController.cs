using MediatR;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.ListCarts;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;
using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
using Ambev.DeveloperEvaluation.Application.Carts.GetCart;
using Ambev.DeveloperEvaluation.Application.Carts.ListCarts;
using Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;
using Ambev.DeveloperEvaluation.Application.Carts.DeleteCart;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts;

/// <summary>
/// Controller for managing cart operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CartsController : BaseController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of CartsController
    /// </summary>
    /// <param name="mediator">The mediator instance</param>
    /// <param name="mapper">The AutoMapper instance</param>
    public CartsController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves a list of all carts with pagination
    /// </summary>
    /// <param name="page">Page number for pagination (default: 1)</param>
    /// <param name="size">Number of items per page (default: 10)</param>
    /// <param name="order">Ordering of results (e.g., "id desc, userId asc")</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of carts</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseWithData<ListCartsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListCarts(
        [FromQuery] int page = 1,
        [FromQuery] int size = 10,
        CancellationToken cancellationToken = default)
    {
        var command = new ListCartsCommand { Page = page, Size = size };
        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<ListCartsResponse>(result);

        return Ok(new ApiResponseWithData<ListCartsResponse>
        {
            Success = true,
            Message = "Carts retrieved successfully",
            Data = response
        });
    }

    /// <summary>
    /// Creates a new cart (which creates a sale with items)
    /// </summary>
    /// <param name="request">The cart creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created cart details with applied discounts and totals</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateCartResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateCart([FromBody] CreateCartRequest request, CancellationToken cancellationToken)
    {
        var validator = new CreateCartRequestValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var command = _mapper.Map<CreateCartCommand>(request);
        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<CreateCartResponse>(result);

        return Created(string.Empty, new ApiResponseWithData<CreateCartResponse>
        {
            Success = true,
            Message = "Cart created successfully",
            Data = response
        });
    }

    /// <summary>
    /// Retrieves a specific cart by ID
    /// </summary>
    /// <param name="id">The cart ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The cart details if found</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseWithData<GetCartResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCart([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetCartCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<GetCartResponse>(result);

        return Ok(new ApiResponseWithData<GetCartResponse>
        {
            Success = true,
            Message = "Cart retrieved successfully",
            Data = response
        });
    }

    /// <summary>
    /// Updates a specific cart
    /// </summary>
    /// <param name="id">The cart ID</param>
    /// <param name="request">The cart update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated cart details</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseWithData<UpdateCartResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateCart(
        [FromRoute] Guid id,
        [FromBody] UpdateCartRequest request,
        CancellationToken cancellationToken)
    {
        var validator = new UpdateCartRequestValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var command = _mapper.Map<UpdateCartCommand>(request);
        command.Id = id;

        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<UpdateCartResponse>(result);

        return Ok(new ApiResponseWithData<UpdateCartResponse>
        {
            Success = true,
            Message = "Cart updated successfully",
            Data = response
        });
    }

    /// <summary>
    /// Deletes (cancels) a specific cart
    /// </summary>
    /// <param name="id">The cart ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success response if the cart was cancelled</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseWithData<DeleteCartResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteCart([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCartCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponseWithData<DeleteCartResult>
        {
            Success = true,
            Message = "Cart cancelled successfully",
            Data = result
        });
    }
}

//using MediatR;
//using Microsoft.AspNetCore.Mvc;
//using AutoMapper;
//using Ambev.DeveloperEvaluation.WebApi.Common;
//using Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;
//using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;
//using Ambev.DeveloperEvaluation.WebApi.Features.Carts.ListCarts;
//using Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;
//using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
//using Ambev.DeveloperEvaluation.Application.Carts.GetCart;
//using Ambev.DeveloperEvaluation.Application.Carts.ListCarts;
//using Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;

//namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts;

///// <summary>
///// Controller for managing cart operations
///// </summary>
//[ApiController]
//[Route("api/[controller]")]
//public class CartsController : BaseController
//{
//    private readonly IMediator _mediator;
//    private readonly IMapper _mapper;

//    /// <summary>
//    /// Initializes a new instance of CartsController
//    /// </summary>
//    /// <param name="mediator">The mediator instance</param>
//    /// <param name="mapper">The AutoMapper instance</param>
//    public CartsController(IMediator mediator, IMapper mapper)
//    {
//        _mediator = mediator;
//        _mapper = mapper;
//    }

//    /// <summary>
//    /// Retrieves a list of all carts with pagination
//    /// </summary>
//    /// <param name="page">Page number for pagination (default: 1)</param>
//    /// <param name="size">Number of items per page (default: 10)</param>
//    /// <param name="order">Ordering of results (e.g., "id desc, userId asc")</param>
//    /// <param name="cancellationToken">Cancellation token</param>
//    /// <returns>Paginated list of carts</returns>
//    [HttpGet]
//    [ProducesResponseType(typeof(ApiResponseWithData<ListCartsResponse>), StatusCodes.Status200OK)]
//    public async Task<IActionResult> ListCarts(
//        [FromQuery] int page = 1,
//        [FromQuery] int size = 10,
//        CancellationToken cancellationToken = default)
//    {
//        var command = new ListCartsCommand { Page = page, Size = size };
//        var result = await _mediator.Send(command, cancellationToken);
//        var response = _mapper.Map<ListCartsResponse>(result);

//        return Ok(new ApiResponseWithData<ListCartsResponse>
//        {
//            Success = true,
//            Message = "Carts retrieved successfully",
//            Data = response
//        });
//    }

//    /// <summary>
//    /// Creates a new cart (which creates a sale with items)
//    /// </summary>
//    /// <param name="request">The cart creation request</param>
//    /// <param name="cancellationToken">Cancellation token</param>
//    /// <returns>The created cart details with applied discounts and totals</returns>
//    [HttpPost]
//    [ProducesResponseType(typeof(ApiResponseWithData<CreateCartResponse>), StatusCodes.Status201Created)]
//    public async Task<IActionResult> CreateCart([FromBody] CreateCartRequest request, CancellationToken cancellationToken)
//    {
//        var validator = new CreateCartRequestValidator();
//        var validationResult = await validator.ValidateAsync(request, cancellationToken);

//        if (!validationResult.IsValid)
//            return BadRequest(validationResult.Errors);

//        var command = _mapper.Map<CreateCartCommand>(request);
//        var result = await _mediator.Send(command, cancellationToken);
//        var response = _mapper.Map<CreateCartResponse>(result);

//        return Created(string.Empty, new ApiResponseWithData<CreateCartResponse>
//        {
//            Success = true,
//            Message = "Cart created successfully",
//            Data = response
//        });
//    }

//    /// <summary>
//    /// Retrieves a specific cart by ID
//    /// </summary>
//    /// <param name="id">The cart ID</param>
//    /// <param name="cancellationToken">Cancellation token</param>
//    /// <returns>The cart details if found</returns>
//    [HttpGet("{id:guid}")]
//    [ProducesResponseType(typeof(ApiResponseWithData<GetCartResponse>), StatusCodes.Status200OK)]
//    public async Task<IActionResult> GetCart([FromRoute] Guid id, CancellationToken cancellationToken)
//    {
//        var command = new GetCartCommand { Id = id };
//        var result = await _mediator.Send(command, cancellationToken);
//        var response = _mapper.Map<GetCartResponse>(result);

//        return Ok(new ApiResponseWithData<GetCartResponse>
//        {
//            Success = true,
//            Message = "Cart retrieved successfully",
//            Data = response
//        });
//    }

//    /// <summary>
//    /// Updates a specific cart
//    /// </summary>
//    /// <param name="id">The cart ID</param>
//    /// <param name="request">The cart update request</param>
//    /// <param name="cancellationToken">Cancellation token</param>
//    /// <returns>The updated cart details</returns>
//    [HttpPut("{id:guid}")]
//    [ProducesResponseType(typeof(ApiResponseWithData<UpdateCartResponse>), StatusCodes.Status200OK)]
//    public async Task<IActionResult> UpdateCart(
//        [FromRoute] Guid id,
//        [FromBody] UpdateCartRequest request,
//        CancellationToken cancellationToken)
//    {
//        var validator = new UpdateCartRequestValidator();
//        var validationResult = await validator.ValidateAsync(request, cancellationToken);

//        if (!validationResult.IsValid)
//            return BadRequest(validationResult.Errors);

//        var command = _mapper.Map<UpdateCartCommand>(request);
//        command.Id = id;

//        var result = await _mediator.Send(command, cancellationToken);
//        var response = _mapper.Map<UpdateCartResponse>(result);

//        return Ok(new ApiResponseWithData<UpdateCartResponse>
//        {
//            Success = true,
//            Message = "Cart updated successfully",
//            Data = response
//        });
//    }

//    /// <summary>
//    /// Deletes a specific cart
//    /// </summary>
//    /// <param name="id">The cart ID</param>
//    /// <param name="cancellationToken">Cancellation token</param>
//    /// <returns>Success response if the cart was deleted</returns>
//    [HttpDelete("{id:guid}")]
//    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
//    public async Task<IActionResult> DeleteCart([FromRoute] Guid id, CancellationToken cancellationToken)
//    {
//        // TODO: Implementar deleção
//        return Ok(new ApiResponse
//        {
//            Success = true,
//            Message = "Cart deleted successfully"
//        });
//    }
//}