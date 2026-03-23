using Microsoft.EntityFrameworkCore;
using NCMS.Core.DTOs.Tables;
using NCMS.Core.Entities;
using NCMS.Infrastructure.Data;

namespace NCMS.Service;

public class UserService
{
    private readonly AppDbContext _context;
    public UserService(AppDbContext context) => _context = context;

    public async Task<List<UserDto>> GetUsersAsync()
    {
        return await _context.Users.OrderBy(u => u.FullName)
            .Select(u => new UserDto
            {
                Id = u.Id, Username = u.Username, FullName = u.FullName,
                Role = u.Role, IsActive = u.IsActive
            }).ToListAsync();
    }

    public async Task<UserDto?> GetUserAsync(int id)
    {
        return await _context.Users.Where(u => u.Id == id)
            .Select(u => new UserDto
            {
                Id = u.Id, Username = u.Username, FullName = u.FullName,
                Role = u.Role, IsActive = u.IsActive
            }).FirstOrDefaultAsync();
    }

    public async Task<UserDto> CreateUserAsync(CreateUserRequest req)
    {
        var user = new User
        {
            Username = req.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            FullName = req.FullName, Role = req.Role
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return (await GetUserAsync(user.Id))!;
    }

    public async Task<UserDto?> UpdateUserAsync(int id, CreateUserRequest req)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;
        user.FullName = req.FullName; user.Role = req.Role;
        if (!string.IsNullOrEmpty(req.Password))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);
        await _context.SaveChangesAsync();
        return await GetUserAsync(id);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;
        user.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}
