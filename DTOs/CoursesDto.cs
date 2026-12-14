using System;
namespace Iknow_Project.ViewModels;

public class CoursesDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }

}
