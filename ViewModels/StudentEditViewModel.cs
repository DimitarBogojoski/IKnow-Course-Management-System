namespace Iknow_Project.ViewModels;
using System.ComponentModel.DataAnnotations;


public class StudentEditViewModel
{
    public int StudentId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateOnly DateOfBirth { get; set; }

    [Required]
    [StringLength(255)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
