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
            student = await _studentService.GetStudentByIdAsync(CurrentStudentId) ?? throw new InvalidOperationException("Student not found"),
            MyEnrollments = await _studentService.ListAllEnrollmentsAsync(CurrentStudentId),
            AllCourses = await _studentService.ListAllCoursesAsync(CurrentStudentId),

        };
        return View(model);
    }

    [HttpGet]
    public IActionResult EditStudentForm() { 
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
        return RedirectToAction(nameof(Index));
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
