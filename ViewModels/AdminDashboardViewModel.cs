using Iknow_Project.Models;

namespace Iknow_Project.ViewModels;

public class AdminDashboardViewModel
{
    public List<AdminTeacherDto> teachers { get; set; } = new();
    public List<Student> students { get; set; } = new();
    public List<AdminTeacherStudentCourseDTO> teacherCourses { get; set; } = new();
}
