using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnCourseProgress", Schema = "learning")]
[Index("IntUserId", "IntCourseId", Name = "UQ_trnCourseProgress_User_Course", IsUnique = true)]
public partial class TrnCourseProgress
{
    [Key]
    [Column("intCourseProgressID")]
    public int IntCourseProgressId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("intCourseID")]
    public int IntCourseId { get; set; }

    [Column("intCompletedLessons")]
    public int IntCompletedLessons { get; set; }

    [Column("intTotalLessons")]
    public int IntTotalLessons { get; set; }

    [Column("decCompletionPercentage", TypeName = "decimal(5, 2)")]
    public decimal DecCompletionPercentage { get; set; }

    [Column("flagCompleted")]
    public bool FlagCompleted { get; set; }

    [Column("dtCompleted")]
    public DateTime? DtCompleted { get; set; }

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("dtLastModified")]
    public DateTime? DtLastModified { get; set; }

    [ForeignKey("IntCourseId")]
    [InverseProperty("TrnCourseProgresses")]
    public virtual MstCourse IntCourse { get; set; } = null!;

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnCourseProgresses")]
    public virtual MstUser IntUser { get; set; } = null!;
}
