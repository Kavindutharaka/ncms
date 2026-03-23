using NCMS.Core;
﻿using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SettingsController : ControllerBase
{
    private readonly AppDbContext _db;
    public SettingsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var s = await _db.RestaurantSettings.FirstOrDefaultAsync();
        if (s == null) return Ok(new { restaurantName = "My Restaurant", address = "", contactNumber = "" });
        return Ok(new { restaurantName = s.RestaurantName, address = s.Address ?? "", contactNumber = s.ContactNumber ?? "" });
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update([FromBody] UpdateSettingsRequest req)
    {
        var s = await _db.RestaurantSettings.FirstOrDefaultAsync();
        if (s == null)
        {
            s = new RestaurantSettings();
            _db.RestaurantSettings.Add(s);
        }
        s.RestaurantName = req.RestaurantName?.Trim() ?? s.RestaurantName;
        s.Address = req.Address?.Trim();
        s.ContactNumber = req.ContactNumber?.Trim();
        s.UpdatedAt = LkTime.Now;
        await _db.SaveChangesAsync();
        return Ok(new { restaurantName = s.RestaurantName, address = s.Address ?? "", contactNumber = s.ContactNumber ?? "" });
    }
}

public class UpdateSettingsRequest
{
    public string? RestaurantName { get; set; }
    public string? Address { get; set; }
    public string? ContactNumber { get; set; }
}
