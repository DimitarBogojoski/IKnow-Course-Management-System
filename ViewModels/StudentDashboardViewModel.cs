using Iknow_Project.Models;

namespace Iknow_Project.ViewModels;

public class StudentDashboardViewModel
{
    public Student student { get; set; } = null!;
    public List<StudentEnrollmentDto> MyEnrollments { get; set; } = new();
    public List<CoursesDto> AllCourses { get; set; } = new();
    public double? AvergaeGrade { get; set; }
}
