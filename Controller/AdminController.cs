using Iknow_Project.Services;
using Iknow_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    readonly IAdminService _adminService;
    readonly IStudentService _studentService;

    public AdminController(IStudentService studentService, IAdminService adminService)
    {
        _studentService = studentService;
        _adminService = adminService;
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
    public async Task<IActionResult> DeleteStudent(int studentId)
    {
        var ok = await _adminService.DeleteStudentAsync(studentId);
        TempData["Message"] = ok ? "Student deleted" : "Student not found";
        return RedirectToAction(nameof(Index));
    }
}
