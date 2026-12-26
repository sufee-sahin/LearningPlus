using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnLessonProgress", Schema = "learning")]
[Index("IntUserId", "IntLessonId", Name = "UQ_trnLessonProgress_User_Lesson", IsUnique = true)]
public partial class TrnLessonProgress
{
    [Key]
    [Column("intLessonProgressID")]
    public int IntLessonProgressId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("intLessonID")]
    public int IntLessonId { get; set; }

    [Column("flagCompleted")]
    public bool FlagCompleted { get; set; }

    [Column("intWatchedDurationMinutes")]
    public int IntWatchedDurationMinutes { get; set; }

    [Column("dtCompleted")]
    public DateTime? DtCompleted { get; set; }

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("dtLastModified")]
    public DateTime? DtLastModified { get; set; }

    [ForeignKey("IntLessonId")]
    [InverseProperty("TrnLessonProgresses")]
    public virtual MstLesson IntLesson { get; set; } = null!;

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnLessonProgresses")]
    public virtual MstUser IntUser { get; set; } = null!;
}
