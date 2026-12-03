using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Iknow_Project.Models;

public partial class Course
{
    [Key]
    public int CourseId { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int TeacherId { get; set; }

    public int AdminId { get; set; }

    [StringLength(20)]
    public string? Grade { get; set; }

    [ForeignKey("AdminId")]
    [InverseProperty("Courses")]
    public virtual Admin Admin { get; set; } = null!;

    [InverseProperty("Course")]
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    [ForeignKey("TeacherId")]
    [InverseProperty("Courses")]
    public virtual Teacher Teacher { get; set; } = null!;
}
