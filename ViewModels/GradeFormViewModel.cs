using System.ComponentModel.DataAnnotations;

namespace Iknow_Project.ViewModels;
public class GradeFormViewModel
{
    public int EnrollmentId { get; set; }
    public string StudentName { get; set; } = "";
    public string CourseTitle { get; set; } = "";

    [Range(5, 10, ErrorMessage = "Grade must be between 5 and 10.")]
    public int? Grade { get; set; }
}