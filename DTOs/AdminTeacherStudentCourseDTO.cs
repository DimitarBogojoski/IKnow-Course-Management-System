using System;
namespace Iknow_Project.ViewModels;
public class AdminTeacherStudentCourseDTO
{
    public string TeacherName { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string CourseTitle { get; set; } = "";
    public int? Grade { get; set; }
    public int Enrollemtid { get; set; }
}
