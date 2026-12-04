using Iknow_Project.Models;
using System;

public interface ICourseService
{
    Task<List<CoursesDto>> ListCoursesAsync();
}
