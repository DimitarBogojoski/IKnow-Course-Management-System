using Iknow_Project.Models;
using Iknow_Project.ViewModels;
using System;

public interface IAdminService
{
    Task<List<AdminTeacherDto>> ListTeachersAsync();
    Task<List<Student>> ListStudentsAsync();
    Task<List<AdminTeacherStudentCourseDTO>> ListTeacherCoursesAsync();
    Task<bool> DeleteUserAsync(int userId);
    Task<TeacherEditViewModel?> GetTeacherEditModelAsync(int teacherId);
    Task<string?> UpdateTeacherAsync(int teacherId, string fullName, string? bio, string email, List<int> courseIds);
    Task<GradeFormViewModel?> GetGradeFormAsync(int enrollmentId);
    Task<bool> SetGradeAsync(int enrollmentId, int? grade);
}
