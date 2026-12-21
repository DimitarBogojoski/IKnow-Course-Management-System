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
            AvergaeGrade = await _enrollmentService.StudentAverageGradeAsync(CurrentStudentId)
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
    public async Task<IActionResult> EditStudentInfoForm() {
        var model = await _studentService.GetEditModelAsync(CurrentStudentId);
        if (model == null) return NotFound();
        return View("EditStudentInfoForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStudentInfo(StudentEditViewModel model)
    {
       if(!ModelState.IsValid) {  return View("EditStudentInfoForm", model); }

        await _studentService.AddorUpdateStudentInfo(
            CurrentStudentId,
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
