using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnDoubts", Schema = "discussion")]
public partial class TrnDoubt
{
    [Key]
    [Column("intDoubtID")]
    public int IntDoubtId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("intCourseID")]
    public int IntCourseId { get; set; }

    [Column("intLessonID")]
    public int? IntLessonId { get; set; }

    [Column("txtDoubtTitle")]
    [StringLength(200)]
    public string TxtDoubtTitle { get; set; } = null!;

    [Column("txtDoubtDescription")]
    public string TxtDoubtDescription { get; set; } = null!;

    [Column("txtDoubtStatus")]
    [StringLength(20)]
    public string TxtDoubtStatus { get; set; } = null!;

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("dtLastModified")]
    public DateTime? DtLastModified { get; set; }

    [Column("flagActive")]
    public bool FlagActive { get; set; }

    [ForeignKey("IntCourseId")]
    [InverseProperty("TrnDoubts")]
    public virtual MstCourse IntCourse { get; set; } = null!;

    [ForeignKey("IntLessonId")]
    [InverseProperty("TrnDoubts")]
    public virtual MstLesson? IntLesson { get; set; }

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnDoubts")]
    public virtual MstUser IntUser { get; set; } = null!;

    [InverseProperty("IntDoubt")]
    public virtual ICollection<TrnDoubtReply> TrnDoubtReplies { get; set; } = new List<TrnDoubtReply>();
}
