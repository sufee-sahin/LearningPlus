using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstLessons", Schema = "course")]
public partial class MstLesson
{
    [Key]
    [Column("intLessonID")]
    public int IntLessonId { get; set; }

    [Column("intSectionID")]
    public int IntSectionId { get; set; }

    [Column("txtLessonTitle")]
    [StringLength(150)]
    public string TxtLessonTitle { get; set; } = null!;

    [Column("txtDescription")]
    [StringLength(500)]
    public string? TxtDescription { get; set; }

    [Column("txtContentType")]
    [StringLength(20)]
    public string TxtContentType { get; set; } = null!;

    [Column("txtContentURL")]
    [StringLength(500)]
    public string? TxtContentUrl { get; set; }

    [Column("intDurationMinutes")]
    public int IntDurationMinutes { get; set; }

    [Column("intSequenceNo")]
    public int IntSequenceNo { get; set; }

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

    [Column("flagFreePreview")]
    public bool FlagFreePreview { get; set; }

    [ForeignKey("IntSectionId")]
    [InverseProperty("MstLessons")]
    public virtual MstCourseSection IntSection { get; set; } = null!;

    [InverseProperty("IntLesson")]
    public virtual ICollection<TrnDoubt> TrnDoubts { get; set; } = new List<TrnDoubt>();

    [InverseProperty("IntLesson")]
    public virtual ICollection<TrnLessonProgress> TrnLessonProgresses { get; set; } = new List<TrnLessonProgress>();
}
