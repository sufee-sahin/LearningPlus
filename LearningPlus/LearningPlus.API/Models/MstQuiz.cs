using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstQuizzes", Schema = "assessment")]
public partial class MstQuiz
{
    [Key]
    [Column("intQuizID")]
    public int IntQuizId { get; set; }

    [Column("intCourseID")]
    public int IntCourseId { get; set; }

    [Column("txtQuizTitle")]
    [StringLength(150)]
    public string TxtQuizTitle { get; set; } = null!;

    [Column("txtDescription")]
    [StringLength(500)]
    public string? TxtDescription { get; set; }

    [Column("intTotalMarks")]
    public int IntTotalMarks { get; set; }

    [Column("intPassingMarks")]
    public int IntPassingMarks { get; set; }

    [Column("intDurationMinutes")]
    public int IntDurationMinutes { get; set; }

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

    [ForeignKey("IntCourseId")]
    [InverseProperty("MstQuizzes")]
    public virtual MstCourse IntCourse { get; set; } = null!;

    [InverseProperty("IntQuiz")]
    public virtual ICollection<MstQuestion> MstQuestions { get; set; } = new List<MstQuestion>();

    [InverseProperty("IntQuiz")]
    public virtual ICollection<TrnQuizAttempt> TrnQuizAttempts { get; set; } = new List<TrnQuizAttempt>();
}
