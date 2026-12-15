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
                Grade = e.Grade ?? 5
            })
            .ToListAsync();
            
    }

    public async Task<List<AdminTeacherDto>> ListTeachersAsync()
    {
        return await _db.Teachers
            .Select(t => new AdminTeacherDto
            {
                FullName = t.FullName,
                CourseTitles = t.Courses.Select(c => c.Title).ToList()
            })
            .ToListAsync();
    }

    public async Task<bool> DeleteStudentAsync(int studentId)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        await _db.Enrollments.Where(e => e.StudentId == studentId).ExecuteDeleteAsync();
        var delete = await _db.Users.Where(u => u.UserId == studentId && u.UserRoleType == "Student")
            .ExecuteDeleteAsync();

        if (delete == 0)
        {
            await tx.RollbackAsync();
            return false;
        }
        await tx.CommitAsync();
        return true;
    }


}
