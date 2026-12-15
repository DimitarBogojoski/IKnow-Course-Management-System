using System;

public class AdminTeacherDto
{
    public string FullName { get; set; } = "";
    public List<string> CourseTitles { get; set; } = new();
    public int TeacherId { get; set; }
}
