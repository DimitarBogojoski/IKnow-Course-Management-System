using Iknow_Project.Models;

namespace Iknow_Project.ViewModels;
public class TeacherDashboardViewModel
{
    public List<TeacherCourseDto> FreeCourses { get; set; } = new();
    public List<TeacherCourseDto> MyCourses { get; set; } = new();
    public List<TeacherCourseDto> MyStudents { get; set; } = new();
}