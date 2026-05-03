using ECommerce.Api.Contracts.Products;
using ECommerce.Application.Products.Commands.CreateProduct;
using ECommerce.Domain.Entities;

using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost]
    public async Task<IActionResult> CreateProduct( CreateProductRequest request)
    {
        var command = new CreateProductCommand(
           request.Name,
           request.Description,
           request.Price,
           request.Currency,
           request.Stock,
           request.Sku
        );
        
        await  _mediator.Send(command);
        return Ok();

    }
    
    
    
}