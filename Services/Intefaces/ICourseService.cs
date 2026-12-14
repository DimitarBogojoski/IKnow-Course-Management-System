using Iknow_Project.Models;
using Iknow_Project.ViewModels;
using System;

public interface ICourseService
{
    Task<List<CoursesDto>> ListCoursesAsync();
}
