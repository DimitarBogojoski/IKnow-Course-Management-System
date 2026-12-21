using Iknow_Project.Data;
using Iknow_Project.Models;
using Iknow_Project.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;

public class EnrollmentService : IEnrollmentService
{
    private readonly IknowDbContext _db;
    public EnrollmentService(IknowDbContext db)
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

    public async Task<List<StudentEnrollmentDto>> ListAllStudentEnrollmentsAsync(int studentId)
    {
        return await _db.Enrollments
     .Where(e => e.StudentId == studentId)
     .Select(e => new StudentEnrollmentDto
     {
         EnrollmentId = e.EnrollmentId,
         CourseId = e.CourseId,
         CourseTitle = e.Course.Title,
         CourseDescription = e.Course.Description,
         StudentName = e.Student.FullName,
         TeacherName = e.Course.Teacher != null ? e.Course.Teacher.FullName : "Waiting for Teacher",
         EnrolledAt = e.EnrolledAt,
         Grade = e.Grade ?? 5
     })
     .ToListAsync();
    }

    public async Task<bool> DropEnrollmentAsync(int studentId, int courseId)
    {
        var deletedEnrollment = await _db.Enrollments
            .Where(e => e.StudentId == studentId && e.CourseId == courseId)
            .ExecuteDeleteAsync();
        return deletedEnrollment > 0;
    }

    public async Task SaveEnrollmentsAsync(int studentId, List<int> courseIds)
    {
        var requested = courseIds.Distinct().ToList();
        var wanted = (await _db.Courses
            .Where(c=>requested.Contains(c.CourseId))
            .Select(c=> c.CourseId)
            .ToListAsync()).ToHashSet();

        var current = await _db.Enrollments
            .Where(e => e.StudentId == studentId)
            .ToListAsync();
        var currentIds = current.Select(e => e.CourseId).ToHashSet();

        _db.RemoveRange(current.Where(e => !wanted.Contains(e.CourseId)));

        foreach(var courseId in wanted.Where(id => !currentIds.Contains(id)))
        {
            _db.Enrollments.Add(new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledAt = DateTime.Now
            });
        }

        await _db.SaveChangesAsync();
    }

    public async Task<double?> StudentAverageGradeAsync(int studentId)
    {
        return await _db.Enrollments
            .Where(e => e.StudentId == studentId && e.Grade != null)
            .AverageAsync(e => (double?)e.Grade);
    }
}