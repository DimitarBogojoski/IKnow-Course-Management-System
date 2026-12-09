using Iknow_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
[Authorize(Roles = "Teacher")]
public class TeacherController : Controller
{
    private readonly ITeacherService _teacherService;

    public TeacherController(ITeacherService teacherService)
    {
        _teacherService = teacherService;
    }
    private int CurrentTeacherId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("Teacher ID not found"));

    public async Task<IActionResult> Index()
    {
        var model = new TeacherDashboardViewModel
        {
            FreeCourses = await _teacherService.ListFreeCoursesAsync(),
            MyCourses = await _teacherService.ListMyCoursesAsync(CurrentTeacherId),
            MyStudents = await _teacherService.ListMyStudentsAsync(CurrentTeacherId),
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TakeCourse(int courseId)
    {
        var ok = await _teacherService.TakeCourseAsync(CurrentTeacherId, courseId);
        TempData["Message"] = ok ? "Course successfully assigned to you." : "Another teacher has assigned this course.";
        return RedirectToAction(nameof(Index));
    }
}
