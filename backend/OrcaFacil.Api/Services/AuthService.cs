using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OrcaFacil.Infrastructure.AppDbContext;
using OrcaFacil.Models.Entities;
using OrcaFacil.Api.Models.Dtos.Auth;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    // Devolve null se o e-mail já existe
    public async Task<AuthResponseDtos?> RegisterAsync(RegisterRequestDtos request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(u => u.Email == email);
        if (exists)
            return null;
        
        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email
        };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return new AuthResponseDtos
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email
        };
    }
}