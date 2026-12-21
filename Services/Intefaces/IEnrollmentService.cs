using Iknow_Project.Models;
using Iknow_Project.ViewModels;
using System;

public interface IEnrollmentService
{
	Task<List<StudentEnrollmentDto>> ListAllStudentEnrollmentsAsync(int studentId);
	Task<bool> AddEnrollmentAsync(int studentId, int courseId);
	Task SaveEnrollmentsAsync(int studentId, List<int> courseIds);
    Task<bool> DropEnrollmentAsync(int studentId, int courseId);
	Task<double?> StudentAverageGradeAsync(int studentId);
}
