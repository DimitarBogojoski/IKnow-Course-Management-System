using System;

public interface ITeacherService
{
    Task<List<TeacherCourseDto>> ListFreeCoursesAsync();
    Task<List<TeacherCourseDto>> ListMyCoursesAsync(int teacherId);
    Task<List<TeacherCourseDto>> ListMyStudentsAsync(int teacherId);
    Task<bool> TakeCourseAsync(int teacherId, int courseId);
}
