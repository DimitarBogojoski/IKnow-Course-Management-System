using Iknow_Project.Data;
using Iknow_Project.Models;
using Iknow_Project.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
public class AuthService : IAuthService
{
    private readonly IknowDbContext _db;
    private readonly IPasswordHasher<User> _hasher = new PasswordHasher<User>();

    public AuthService(IknowDbContext db)
    {
        _db = db;
    }

    public async Task<User?> ValidateAsync(string email, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
            return null;
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Success ? user : null;
    }
}
