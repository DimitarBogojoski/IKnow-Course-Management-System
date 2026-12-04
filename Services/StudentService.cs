using Iknow_Project.Data;
using Iknow_Project.Models;
using Iknow_Project.Services;
using Iknow_Project.ViewModels;
using Microsoft.EntityFrameworkCore;

public class StudentService : IStudentService
{
    private readonly IknowDbContext _db;
    public StudentService(IknowDbContext db)
    {
        _db = db;
    }

    public async Task<Student?> AddorUpdateStudentInfo(int studentId, DateOnly dateOfBirth, string address, string email)
    {
        Student s= await GetStudentByIdAsync(studentId) ?? throw new InvalidOperationException("Student not found");
        s.Address = address;
        s.DateOfBirth = dateOfBirth;
        
        var existingEmail = _db.Users.FirstOrDefault(u => u.UserId == studentId)?.Email ?? throw new InvalidOperationException("User not found");
        if (existingEmail != email) { s.User.Email = email; }
        
        await _db.SaveChangesAsync();
        return s;
    }

    public Task<Student?> GetStudentByIdAsync(int studentId)
    {
        return _db.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.UserId == studentId);
    }
}
