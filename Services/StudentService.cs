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
    public async Task<bool> AddEnrollmentAsync(int studentId, int courseId)
    {
        var exists = await _db.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
        if (exists) { return false; }

        _db.Enrollments.Add(new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrolledAt = DateTime.Now
        });

        await _db.SaveChangesAsync();
        return true;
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

    public Task<List<CoursesDto>> ListAllCoursesAsync(int studentId)
    {
        return _db.Courses
            .Select(c => new CoursesDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description
            })
            .ToListAsync();
    }

    public  async Task<List<StudentEnrollmentDto>> ListAllEnrollmentsAsync(int studentId)
    {
        return await _db.Enrollments
             .Where(e => e.StudentId == studentId)
             .Select(e => new StudentEnrollmentDto
             {
                 student = e.Student,
                 course = e.Course,
                 EnrolledAt = DateOnly.FromDateTime(e.EnrolledAt)
             })
             .ToListAsync();
    }
}
