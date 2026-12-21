using Iknow_Project.ViewModels;
using System;

public interface ITeacherService
{
    Task<List<TeacherCourseDto>> ListFreeCoursesAsync();
    Task<List<TeacherCourseDto>> ListMyCoursesAsync(int teacherId);
    Task<List<TeacherCourseDto>> ListMyStudentsAsync(int teacherId);
    Task<bool> TakeCourseAsync(int teacherId, int courseId);
    Task<bool> SetGradeAsync(int teacherId, int enrollmentId, int? grade);
    Task<GradeFormViewModel?> GetGradeFormAsync(int teacherId, int enrollmentId);
    Task<CourseStatsDto?> GetCourseStatsAsync(int teacherId, int courseId);
}
