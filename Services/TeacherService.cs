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

    public async Task<CourseStatsDto?> GetCourseStatsAsync(int teacherId, int courseId)
    {
        var course = await _db.Courses
            .Where(c => c.CourseId == courseId && c.TeacherId == teacherId)
            .Select(c => new { c.CourseId, c.Title, StudentCount = c.Enrollments.Count })
            .FirstOrDefaultAsync();
        if (course == null) return null;

        var grades = await _db.Enrollments
            .Where(e => e.CourseId == courseId && e.Grade != null)
            .Select(e => e.Grade!.Value)
            .OrderBy(g => g)
            .ToListAsync();

        var stats = new CourseStatsDto
        {
            CourseId = course.CourseId,
            Title = course.Title,
            StudentCount = course.StudentCount,
            GradedCount = grades.Count
        };

        if(grades.Count==0) return null;
        //Median
        var n = grades.Count;
        stats.Median = n % 2 == 1 ? grades[n/2] : (grades[n/2-1] + grades[n/2]) / 2.0;
        //Mode
        var groups = grades.GroupBy(g => g).Select(g => new { Grades = g.Key, Count = g.Count() }).ToList();
        var top=groups.Max(g=>g.Count);
        stats.Modes = groups.Where(g => g.Count == top).Select(g => g.Grades).OrderBy(g => g).ToList();

        stats.Average = grades.Average();
        stats.Distribution= groups.OrderBy(g=>g.Grades).ToDictionary(g=>g.Grades, g => g.Count);

        return stats;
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
            .Where(e => e.EnrollmentId == enrollmentId      
                     && e.Course.TeacherId == teacherId)    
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