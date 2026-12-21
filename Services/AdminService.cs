using Iknow_Project.Data;
using Iknow_Project.Models;
using Iknow_Project.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;

public class AdminService : IAdminService
{
    private readonly IknowDbContext _db;
    public AdminService(IknowDbContext db)
    {
        _db = db;
    }
    public async Task<List<Student>> ListStudentsAsync()
    {
        return await _db.Students.ToListAsync();
    }

    public async Task<List<AdminTeacherStudentCourseDTO>> ListTeacherCoursesAsync()
    {
        return await _db.Courses
            .OrderBy(c => c.Title)
            .SelectMany(
            c => c.Enrollments.DefaultIfEmpty(),
            (c, e) => new AdminTeacherStudentCourseDTO
            {
                CourseTitle = c.Title,
                TeacherName = c.Teacher != null ? c.Teacher.FullName : "No Teacher yet",
                StudentName = e != null ? e.Student.FullName : "No Student yet",
                Grade = e.Grade ?? 5,
                Enrollemtid = e.EnrollmentId
            })
            .ToListAsync();
            
    }

    public async Task<List<AdminTeacherDto>> ListTeachersAsync()
    {
        return await _db.Teachers
            .Select(t => new AdminTeacherDto
            {
                TeacherId = t.UserId,
                FullName = t.FullName,
                CourseTitles = t.Courses.Select(c => c.Title).ToList()
            })
            .ToListAsync();
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
        var role = await _db.Users
            .Where(u => u.UserId == userId)
            .Select(u => u.UserRoleType)
            .FirstOrDefaultAsync();

        if (role is null || (role != "Student" && role != "Teacher"))
            return false;

        await using var tx = await _db.Database.BeginTransactionAsync();

        if (role == "Student")
        {
            await _db.Enrollments
                .Where(e => e.StudentId == userId)
                .ExecuteDeleteAsync();
        }
        else 
        {
            await _db.Courses
                .Where(c => c.TeacherId == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.TeacherId, (int?)null));
        }

        var deleted = await _db.Users
            .Where(u => u.UserId == userId)
            .ExecuteDeleteAsync();

        if (deleted == 0)
        {
            await tx.RollbackAsync();
            return false;
        }

        await tx.CommitAsync();
        return true;
    }

    public async Task<TeacherEditViewModel?> GetTeacherEditModelAsync(int teacherId)
    {
        var model = await _db.Teachers
            .Where(t => t.UserId == teacherId)
            .Select(t => new TeacherEditViewModel
            {
                TeacherId = t.UserId,
                FullName = t.FullName,
                Bio = t.Bio,
                Email = t.User.Email
            })
            .FirstOrDefaultAsync();

        if (model == null) return null;

        model.AvailableCourses = await _db.Courses
            .Where(c => c.TeacherId == teacherId || c.TeacherId == null)
            .OrderBy(c => c.Title)
            .Select(c => new TeacherCourseDto { CourseId = c.CourseId, Title = c.Title })
            .ToListAsync();

        model.SelectedCourseIds = await _db.Courses
            .Where(c => c.TeacherId == teacherId)
            .Select(c => c.CourseId)
            .ToListAsync();

        return model;
    }

    public async Task<string?> UpdateTeacherAsync(
    int teacherId, string fullName, string? bio, string email, List<int> courseIds)
    {
        email = email.Trim().ToLowerInvariant();

        var teacher = await _db.Teachers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.UserId == teacherId);
        if (teacher == null) return "Teacher not found.";

        var taken = await _db.Users.AnyAsync(u => u.Email == email && u.UserId != teacherId);
        if (taken) return "Another account already uses this email.";

        teacher.FullName = fullName.Trim();
        teacher.Bio = string.IsNullOrWhiteSpace(bio) ? null : bio.Trim();
        teacher.User.Email = email;

        var wanted = (courseIds ?? new List<int>()).ToHashSet();

        var candidates = await _db.Courses
            .Where(c => c.TeacherId == teacherId || c.TeacherId == null)
            .ToListAsync();

        foreach (var course in candidates)
        {
            if (wanted.Contains(course.CourseId))
                course.TeacherId = teacherId;        
            else if (course.TeacherId == teacherId)
                course.TeacherId = null;             
        }

        await _db.SaveChangesAsync();   
        return null;
    }

    public async Task<GradeFormViewModel?> GetGradeFormAsync(int enrollmentId)
    {
        return await _db.Enrollments
            .Where(e => e.EnrollmentId == enrollmentId)
            .Select(e => new GradeFormViewModel
            {
                EnrollmentId = e.EnrollmentId,
                StudentName = e.Student.FullName,
                CourseTitle = e.Course.Title,
                Grade = e.Grade
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> SetGradeAsync(int enrollmentId, int? grade)
    {
        if (grade is < 5 or > 10) return false;
        var updated = await _db.Enrollments
               .Where(e => e.EnrollmentId == enrollmentId)
               .ExecuteUpdateAsync(s => s.SetProperty(e => e.Grade, grade));
        return updated > 0;
    }
}
