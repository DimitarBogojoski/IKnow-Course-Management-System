using System.ComponentModel.DataAnnotations;

namespace Iknow_Project.ViewModels;

public class TeacherEditViewModel
{
    public int TeacherId { get; set; }
    [Required]
    public string FullName { get; set; } = "";
    public string? Bio { get; set; }
    [Required,EmailAddress]
    public string Email { get; set; } = "";
    public List<TeacherCourseDto> AvailableCourses { get; set; } = new();
    public List<int> SelectedCourseIds { get; set; } = new();
}
