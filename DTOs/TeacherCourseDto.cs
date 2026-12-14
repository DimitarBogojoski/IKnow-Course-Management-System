using System;
namespace Iknow_Project.ViewModels;

public class TeacherCourseDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int StudentCount { get; set; }
    public string StudentIndex { get; set; } = "";
    public int Grade { get; set; }
    public int EnrollmentId { get; set; }
    public string StudentName { get; set; } = "";
    public DateTime EnrolledAt { get; set; }
}
