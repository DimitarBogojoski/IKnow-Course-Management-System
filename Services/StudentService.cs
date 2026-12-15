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
        var student= await GetStudentByIdAsync(studentId) ?? throw new InvalidOperationException("Student not found");
        student.Address = address;
        student.DateOfBirth = dateOfBirth;
        
        var existingEmail = _db.Users.FirstOrDefault(u => u.UserId == studentId)?.Email ?? throw new InvalidOperationException("User not found");
        if (existingEmail != email) { student.User.Email = email; }
        
        await _db.SaveChangesAsync();
        return student;
    }


    public async Task<StudentEditViewModel?> GetEditModelAsync(int studentId)
    {
        var student = await GetStudentByIdAsync(studentId);
        if (student == null) return null;
        return new StudentEditViewModel
        {
            StudentId = student.UserId,
            DateOfBirth = student.DateOfBirth ?? DateOnly.MaxValue,
            Address = student.Address ?? "",
            Email = student.User.Email
        };
    }

    public Task<Student?> GetStudentByIdAsync(int studentId)
    {
        return _db.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.UserId == studentId);
    }

}
