using Iknow_Project.Models;

namespace Iknow_Project.ViewModels
{
    public class StudentEnrollmentDto
    {
        public Student student { get; set; } = null!;
        public Course course { get; set; } = null!;
        public DateOnly? EnrolledAt { get; set; }
    }
}
