using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstCourses", Schema = "course")]
public partial class MstCourse
{
    [Key]
    [Column("intCourseID")]
    public int IntCourseId { get; set; }

    [Column("intCategoryID")]
    public int IntCategoryId { get; set; }

    [Column("intInstructorID")]
    public Guid IntInstructorId { get; set; }

    [Column("txtCourseName")]
    [StringLength(150)]
    public string TxtCourseName { get; set; } = null!;

    [Column("txtDescription")]
    public string? TxtDescription { get; set; }

    [Column("txtThumbnailURL")]
    [StringLength(500)]
    public string? TxtThumbnailUrl { get; set; }

    [Column("txtCourseLevel")]
    [StringLength(20)]
    public string TxtCourseLevel { get; set; } = null!;

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("txtCreatedBy")]
    [StringLength(50)]
    public string TxtCreatedBy { get; set; } = null!;

    [Column("dtLastModified")]
    public DateTime? DtLastModified { get; set; }

    [Column("txtLastModifiedBy")]
    [StringLength(50)]
    public string? TxtLastModifiedBy { get; set; }

    [Column("flagActive")]
    public bool FlagActive { get; set; }

    [Column("flagPublished")]
    public bool FlagPublished { get; set; }

    [ForeignKey("IntCategoryId")]
    [InverseProperty("MstCourses")]
    public virtual MstCategory IntCategory { get; set; } = null!;

    [ForeignKey("IntInstructorId")]
    [InverseProperty("MstCourses")]
    public virtual MstUser IntInstructor { get; set; } = null!;

    [InverseProperty("IntCourse")]
    public virtual ICollection<MstCourseSection> MstCourseSections { get; set; } = new List<MstCourseSection>();

    [InverseProperty("IntCourse")]
    public virtual ICollection<MstQuiz> MstQuizzes { get; set; } = new List<MstQuiz>();

    [InverseProperty("IntCourse")]
    public virtual ICollection<TrnCourseProgress> TrnCourseProgresses { get; set; } = new List<TrnCourseProgress>();

    [InverseProperty("IntCourse")]
    public virtual ICollection<TrnCourseReview> TrnCourseReviews { get; set; } = new List<TrnCourseReview>();

    [InverseProperty("IntCourse")]
    public virtual ICollection<TrnDoubt> TrnDoubts { get; set; } = new List<TrnDoubt>();

    [InverseProperty("IntCourse")]
    public virtual ICollection<TrnEnrollment> TrnEnrollments { get; set; } = new List<TrnEnrollment>();
}
