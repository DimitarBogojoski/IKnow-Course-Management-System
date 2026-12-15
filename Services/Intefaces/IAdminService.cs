using Iknow_Project.Models;
using Iknow_Project.ViewModels;
using System;

public interface IAdminService
{
    Task<List<AdminTeacherDto>> ListTeachersAsync();
    Task<List<Student>> ListStudentsAsync();
    Task<List<AdminTeacherStudentCourseDTO>> ListTeacherCoursesAsync();
    Task<bool> DeleteStudentAsync(int studentId);
}
