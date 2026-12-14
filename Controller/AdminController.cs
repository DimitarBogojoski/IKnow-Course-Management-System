using Iknow_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    readonly IAdminService? _adminService;

    public AdminController(IAdminService? adminService)
    {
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
}
