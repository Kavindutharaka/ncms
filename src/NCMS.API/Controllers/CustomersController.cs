using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCMS.Core.DTOs.Customers;
using NCMS.Service;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _service;
    public CustomersController(CustomerService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCustomerRequest req)
    {
        var result = await _service.CreateAsync(req);
        return Ok(result);
    }

    [HttpGet("{id}/balance-sheet")]
    public async Task<IActionResult> BalanceSheet(int id)
    {
        var result = await _service.GetBalanceSheetAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("settle")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Settle([FromBody] SettleCreditRequest req)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var result = await _service.SettleCreditAsync(req, userId);
        return result == null ? BadRequest() : Ok(result);
    }
}