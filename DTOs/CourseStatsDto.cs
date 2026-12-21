namespace Iknow_Project.ViewModels;

public class CourseStatsDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public int StudentCount { get; set; }          
    public int GradedCount { get; set; }           
    public double? Median { get; set; }
    public List<int> Modes { get; set; } = new();  
    public double? Average { get; set; }
    public Dictionary<int, int> Distribution { get; set; } = new();   
}
