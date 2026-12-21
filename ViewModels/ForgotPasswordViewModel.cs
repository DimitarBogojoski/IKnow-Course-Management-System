using System.ComponentModel.DataAnnotations;

namespace Iknow_Project.ViewModels;

public class ForgotPasswordViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";
}