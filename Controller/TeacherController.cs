using Iknow_Project.Models;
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
    [HttpGet]
    public async Task<IActionResult> GradeForm(int enrollmentId)
    {
        var model = await _teacherService.GetGradeFormAsync(CurrentTeacherId, enrollmentId);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GradeForm(GradeFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var info = await _teacherService.GetGradeFormAsync(CurrentTeacherId, model.EnrollmentId);
            if (info == null) return NotFound();
            model.StudentName = info.StudentName;
            model.CourseTitle = info.CourseTitle;
            return View(model);
        }
        var ok = await _teacherService.SetGradeAsync(CurrentTeacherId, model.EnrollmentId, model.Grade ?? 0);
        if (!ok) return NotFound();
        TempData["Message"] = "Grade updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> CourseStats(int id)
    {
        var model = await _teacherService.GetCourseStatsAsync(CurrentTeacherId, id);
        if(model == null) return NotFound($"No course {id} taught by teacher {CurrentTeacherId}");
        return View(model);
    }
}
