using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Iknow_Project.Models;

[Index("StudentId", "CourseId", Name = "UQ_Enrolments_Student_Course", IsUnique = true)]
public partial class Enrolment
{
    [Key]
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public DateTime EnrolledAt { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = null!;

    [ForeignKey("CourseId")]
    [InverseProperty("Enrolments")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("Enrolments")]
    public virtual Student Student { get; set; } = null!;
}
