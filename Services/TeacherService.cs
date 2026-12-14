using Iknow_Project.Data;
using Iknow_Project.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;

public class TeacherService : ITeacherService
{
    private readonly IknowDbContext _db;

    public TeacherService(IknowDbContext db)
    {
        _db = db;
    }

    public async Task<GradeFormViewModel?> GetGradeFormAsync(int teacherId, int enrollmentId)
    {
        return await _db.Enrollments
            .Where(e=>e.EnrollmentId == enrollmentId && e.Course.TeacherId == teacherId)
            .Select(e => new GradeFormViewModel
            {
                EnrollmentId = e.EnrollmentId,
                StudentName = e.Student.FullName,
                CourseTitle = e.Course.Title,
                Grade = e.Grade
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<TeacherCourseDto>> ListFreeCoursesAsync()
    {
        return await _db.Courses
            .Where(c => c.TeacherId == null)
            .Select(c => new TeacherCourseDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                StudentCount = c.Enrollments.Count(),
            })
            .ToListAsync();
    }

    public async Task<List<TeacherCourseDto>> ListMyCoursesAsync(int teacherId)
    {
        return await _db.Courses
       .Where(c => c.TeacherId == teacherId)
       .Select(c => new TeacherCourseDto
       {
           CourseId = c.CourseId,
           Title = c.Title,
           Description = c.Description,
           StudentCount = c.Enrollments.Count(),
           StudentName = c.Enrollments.Select(e => e.Student.FullName).FirstOrDefault() ?? "",
           EnrolledAt = c.Enrollments.Select(e => e.EnrolledAt).FirstOrDefault()
       })
       .ToListAsync();
    }

    public async Task<List<TeacherCourseDto>> ListMyStudentsAsync(int teacherId)
    {
       return await _db.Enrollments
            .Where(e => e.Course.TeacherId == teacherId)
            .Select(e => new TeacherCourseDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseId = e.CourseId,
                Title = e.Course.Title,
                Description = e.Course.Description,
                StudentCount = e.Course.Enrollments.Count(),
                StudentIndex = e.Student.IndexNumber.ToString() ?? "",
                Grade = e.Grade?? 5,
                StudentName = e.Student.FullName,
                EnrolledAt = e.EnrolledAt
            })
            .ToListAsync();
    }

    public async Task<bool> SetGradeAsync(int teacherId, int enrollmentId, int? grade)
    {
        if (grade is < 5 or > 10) return false;

        var updated = await _db.Enrollments
            .Where(e => e.EnrollmentId == enrollmentId      // ← picks the one student
                     && e.Course.TeacherId == teacherId)    // ← only checks ownership
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Grade, grade));

        return updated > 0;
    }

    public async Task<bool> TakeCourseAsync(int teacherId, int courseId)
    {
        var updated = await _db.Courses
            .Where(c => c.CourseId == courseId && c.TeacherId == null)
            .ExecuteUpdateAsync(c => c.SetProperty(c => c.TeacherId, teacherId));
        return updated > 0;
    }
}