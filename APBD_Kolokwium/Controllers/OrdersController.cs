namespace APBD_Kolokwium.Controllers;
using APBD_Kolokwium.DTOs;
using APBD_Kolokwium.Services;
using APBD_Kolokwium.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IDbService _dbService;

    public OrdersController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<GetOrdersDto>> GetOrders([FromRoute] int id)
    {
        try
        {
            var res = await _dbService.GetOrders(id);
            return Ok(res);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}