using CineReserve.Application.DTOs.Auth;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Entities;
using CineReserve.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    private readonly IJwtService _jwtService;

    public AuthService(
        AppDbContext context,
        IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingUser =
            await _context.Users
            .FirstOrDefaultAsync(x => x.Email == dto.Email);

        if (existingUser != null)
            throw new Exception("Email already exists");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = dto.Password,
            Role = "User",
            CreditBalance = 5000
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        var token = _jwtService.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            FullName = user.FullName,
            Role = user.Role
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user =
            await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Email == dto.Email &&
                x.PasswordHash == dto.Password);

        if (user == null)
            throw new Exception("Invalid credentials");

        var token = _jwtService.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            FullName = user.FullName,
            Role = user.Role
        };
    }
}