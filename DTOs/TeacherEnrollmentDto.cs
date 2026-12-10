using System;

public class TeacherEnrollmentDto
{
    public int EnrollmentId { get; set; }
    public string StudentName { get; set; } = "";
    public string CourseTitle { get; set; } = "";
    public DateTime EnrolledAt { get; set; }
    public int? Grade { get; set; }
}
