namespace Iknow_Project.ViewModels
{
    public class StudentEnrollmentDto
    {
        public int EnrollmentId { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = "";
        public string? CourseDescription { get; set; }
        public string StudentName { get; set; } = "";
        public string TeacherName { get; set; } = "Waiting for a teacher";
        public DateTime EnrolledAt { get; set; }
        public int Grade { get; set; }
    }
}