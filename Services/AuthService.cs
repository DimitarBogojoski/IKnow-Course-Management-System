using Iknow_Project.Data;
using Iknow_Project.Models;
using Iknow_Project.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
public class AuthService : IAuthService
{
    private readonly IknowDbContext _db;
    private readonly IPasswordHasher<User> _hasher = new PasswordHasher<User>();
    private readonly ITimeLimitedDataProtector _protector;
    public AuthService(IknowDbContext db, IDataProtectionProvider dataProtection)
    {
        _db = db;
        _protector = dataProtection
            .CreateProtector("Iknow.PasswordReset")
            .ToTimeLimitedDataProtector();
    }

    private async Task<int> GenerateStudentIndexAsync()
    {
        while (true)
        {
            var Index = Random.Shared.Next(100000, 1000000);
            var existingIndex = await _db.Students.AnyAsync(s => s.IndexNumber == Index);
            if (!existingIndex) return Index;
        }
    }

    public async Task<User?> RegisterAsync(string email, string password, string fullName, string role)
    {
        User user;
        email = email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            return null;
        }
        if (role == "Admin")
        {
            user = new User
            {
                Email = email,
                UserRoleType = "Admin",
                Admin = new Admin
                {
                    FullName = fullName,
                }
            };
        }
        else if (role == "Teacher")
        {
            user = new User
            {
                Email = email,
                UserRoleType = "Teacher",
                Teacher = new Teacher
                {
                    FullName = fullName,
                    Bio = "",
                    Courses = new List<Course>()
                }
            };
        }
        else
        {
            user = new User
            {
                Email = email,
                UserRoleType = "Student",
                Student = new Student
                {
                    FullName = fullName,
                    IndexNumber = await GenerateStudentIndexAsync()
                }
            };
        }
        user.PasswordHash = _hasher.HashPassword(user, password);
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> ValidateAsync(string email, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
            return null;
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Success ? user : null;
    }

    private static string Stamp(User user)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(user.PasswordHash)));
    }

    public async Task<string?> CreatePasswordResetTokenAsync(string email)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return null;
        return _protector.Protect($"{user.UserId}|{Stamp(user)}", TimeSpan.FromMinutes(30));
}
    public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
    {
        string payload;
        try { payload = _protector.Unprotect(token, out _); }
        catch (CryptographicException) { return false; }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email.Trim().ToLowerInvariant());
        if (user == null || payload != $"{user.UserId}|{Stamp(user)}") return false;

        user.PasswordHash = _hasher.HashPassword(user, newPassword);
        await _db.SaveChangesAsync();
        return true;
    }
}
