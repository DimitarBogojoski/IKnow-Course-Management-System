using Iknow_Project.Data;
using Iknow_Project.Models;
using Iknow_Project.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;

public class CourseService : ICourseService
{

    private readonly IknowDbContext _db;

    public CourseService(IknowDbContext db) { _db = db; }

    public Task<List<CoursesDto>> ListCoursesAsync()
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
}
