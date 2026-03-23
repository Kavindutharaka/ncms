using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCMS.Service;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class KotController : ControllerBase
{
    private readonly KotService _service;
    public KotController(KotService service) => _service = service;

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending() => Ok(await _service.GetPendingKotsAsync());

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        => await _service.UpdateKotStatusAsync(id, status) ? Ok() : NotFound();
}
