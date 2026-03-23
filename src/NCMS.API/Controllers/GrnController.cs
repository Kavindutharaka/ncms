using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCMS.Core.DTOs.Grn;
using NCMS.Service;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GrnController : ControllerBase
{
    private readonly GrnService _service;
    public GrnController(GrnService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        => Ok(await _service.GetGrnsAsync(from, to));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetGrnAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGrnRequest req)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _service.CreateGrnAsync(req, userId));
    }
}
