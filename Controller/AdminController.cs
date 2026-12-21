using Iknow_Project.Models;
using Iknow_Project.Services;
using Iknow_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;
    private readonly IStudentService _studentService;
    private readonly IAuthService _auth;

    public AdminController(IStudentService studentService, IAdminService adminService, IAuthService auth)
    {
        _studentService = studentService;
        _adminService = adminService;
        _auth = auth;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            teachers = await _adminService.ListTeachersAsync(),
            students = await _adminService.ListStudentsAsync(),
            teacherCourses = await _adminService.ListTeacherCoursesAsync()
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditStudentInfoForm(int id)
    {
        var model = await _studentService.GetEditModelAsync(id);
        if (model == null) return NotFound();
        return View("EditStudentInfoForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStudentInfo(StudentEditViewModel model)
    {
        if (!ModelState.IsValid) return View("EditStudentInfoForm",model);

        await _studentService.AddorUpdateStudentInfo(
            model.StudentId,
            model.DateOfBirth,
            model.Address,
            model.Email
            );
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUserConfirmed(int userId)
    {
        var ok = await _adminService.DeleteUserAsync(userId);
        TempData["Message"] = ok ? "User deleted" : "User not found";
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> EditTeacherForm(int id)
    {
        Console.WriteLine($"EditTeacher GET id={id}");
        var model = await _adminService.GetTeacherEditModelAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTeacherForm(TeacherEditViewModel model)
    {
        if (!ModelState.IsValid) 
        {
            await ReloadCoursesAsync(model);
            return View(model); }

        var error = await _adminService.UpdateTeacherAsync(
            model.TeacherId,
            model.FullName,
            model.Bio,
            model.Email,
            model.SelectedCourseIds
            );

        if (error != null)
        {
            ModelState.AddModelError("", error);
            await ReloadCoursesAsync(model);
            return View(model);
        }

        TempData["Message"] = "Teacher updated";
        return RedirectToAction(nameof(Index));
    }

    private async Task ReloadCoursesAsync(TeacherEditViewModel model)
    {
        var current = await _adminService.GetTeacherEditModelAsync(model.TeacherId);
        model.AvailableCourses = current?.AvailableCourses ?? new List<TeacherCourseDto>();
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) { return View(model); }
        var result = await _auth.RegisterAsync(model.Email, model.Password, model.FullName, model.Role);
        if (result == null)
        {
            ModelState.AddModelError(nameof(model.Email), "Registration failed. Please try again.");
            return View(model);
        }
        return RedirectToAction("Login", "Account");
    }
    [HttpGet]
    public async Task<IActionResult> GradeForm(int enrollmentId)
    {
        var model = await _adminService.GetGradeFormAsync(enrollmentId);
        if (model == null) return NotFound();
        return View("GradeForm",model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GradeForm(GradeFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var info = await _adminService.GetGradeFormAsync(model.EnrollmentId);
            if (info == null) return NotFound();
            model.StudentName = info.StudentName;
            model.CourseTitle = info.CourseTitle;
            return View(model);
        }

        var ok = await _adminService.SetGradeAsync(model.EnrollmentId, model.Grade);
        if (!ok) return NotFound();

        TempData["Message"] = "Grade saved.";
        return RedirectToAction(nameof(Index));
    }
}
