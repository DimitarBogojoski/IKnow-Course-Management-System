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

    private async Task<int> GenerateStudentIndexAsync()
    {
        while (true)
        {
            var Index = Random.Shared.Next(100000, 1000000);   // 6 digits
            var existingIndex = await _db.Students.AnyAsync(s => s.IndexNumber == Index);
            if (!existingIndex) return Index;
        }
    }

    public async Task<User?> RegisterAsync(string email, string password, string fullName, string role)
    {
        var user = new User();
        email = email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            return null; 
        }
        if (role == "Student")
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
        if (role == "Teacher")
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

}
