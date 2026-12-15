using Iknow_Project.Models;
using Iknow_Project.ViewModels;
namespace Iknow_Project.Services;

public interface IStudentService
{
    Task<Student?> AddorUpdateStudentInfo(int studentId, DateOnly dateOfBirth, string address, string email);
    Task<Student?> GetStudentByIdAsync(int studentId);
    Task<StudentEditViewModel?> GetEditModelAsync(int studentId);
}
