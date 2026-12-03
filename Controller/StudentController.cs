using Iknow_Project.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Iknow_Project.Services;
using Iknow_Project.ViewModels;
[Authorize(Roles = "Student")]
public class StudentController : Controller
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    private int CurrentStudentId =>
    int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Student ID not found"));

    public async Task<IActionResult> Index()
    {
        var model = new StudentDashboardViewModel
        {
            student = await _studentService.GetStudentByIdAsync(CurrentStudentId),
            MyEnrollments = await _studentService.ListAllEnrollmentsAsync(CurrentStudentId),
            AllCourses = await _studentService.ListAllCoursesAsync(CurrentStudentId)
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Enroll(int courseId)
    {
        var success = await _studentService.AddEnrollmentAsync(CurrentStudentId, courseId);
        if (!success)
        {
            ModelState.AddModelError("", "You are already enrolled in this course.");
        }
        return RedirectToAction(nameof(Index));
    }
}
