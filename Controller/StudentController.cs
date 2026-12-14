using Iknow_Project.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Iknow_Project.Services;
using Iknow_Project.ViewModels;
using System;
[Authorize(Roles = "Student")]
public class StudentController : Controller
{
    private readonly IStudentService _studentService;
    private readonly ICourseService _courseService;
    private readonly IEnrollmentService _enrollmentService;

    public StudentController(IStudentService studentService, ICourseService courseService, IEnrollmentService enrollmentService)
    {
        _studentService = studentService;
        _courseService = courseService;
        _enrollmentService = enrollmentService;
    }

    private int CurrentStudentId =>
    int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Student ID not found"));

    public async Task<IActionResult> SInfo()
    {
        var model = new StudentDashboardViewModel
        {
            student = await _studentService.GetStudentByIdAsync(CurrentStudentId) ?? throw new InvalidOperationException("Student not found"),
            MyEnrollments = await _enrollmentService.ListAllStudentEnrollmentsAsync(CurrentStudentId),
        };
        return View(model);
    }

    public async Task<IActionResult> AllCourses()
    {
        var model = new StudentDashboardViewModel
        { 
            AllCourses = await _courseService.ListCoursesAsync() ?? throw new InvalidOperationException("No course found"),

        };
        return View(model);
    }

    public async Task<IActionResult> SEnrolled()
    {
        var model = new StudentDashboardViewModel
        {
            MyEnrollments = await _enrollmentService.ListAllStudentEnrollmentsAsync(CurrentStudentId),
            AllCourses = await _courseService.ListCoursesAsync() ?? throw new InvalidOperationException("No course found")
        };
        return View(model);
    }

    [HttpGet]
    public IActionResult EditStudentInfoForm() { 
    var student = _studentService.GetStudentByIdAsync(CurrentStudentId).Result ?? throw new InvalidOperationException("Student not found");
        var model = new StudentEditViewModel
        {
            StudentId = student.UserId,
            DateOfBirth = student.DateOfBirth ?? DateOnly.MinValue,
            Address = student.Address ?? string.Empty,
            Email = student.User.Email ?? string.Empty
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStudentInfo(StudentEditViewModel model)
    {
       if(!ModelState.IsValid) {  return View("EditStudentForm", model); }

        await _studentService.AddorUpdateStudentInfo(
            model.StudentId,
            model.DateOfBirth,
            model.Address,
            model.Email
         );
        return RedirectToAction(nameof(SInfo));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEnrollments(List<int> courseIds)
    {
        await _enrollmentService.SaveEnrollmentsAsync(CurrentStudentId, courseIds ?? new List<int>());
        TempData["SuccessMessage"] = "Enrollments updated successfully.";
        return RedirectToAction(nameof(SEnrolled));

    }
}
