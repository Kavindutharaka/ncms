using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCMS.Core.DTOs.Tables;
using NCMS.Service;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly TableService _service;
    public ReservationsController(TableService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DateTime? date, [FromQuery] string? status)
        => Ok(await _service.GetReservationsAsync(date, status));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReservationRequest req)
        => Ok(await _service.CreateReservationAsync(req));

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        => await _service.UpdateReservationStatusAsync(id, status) ? Ok() : NotFound();
}
