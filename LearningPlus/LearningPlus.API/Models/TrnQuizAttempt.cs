using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnQuizAttempts", Schema = "assessment")]
public partial class TrnQuizAttempt
{
    [Key]
    [Column("intQuizAttemptID")]
    public int IntQuizAttemptId { get; set; }

    [Column("intQuizID")]
    public int IntQuizId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("dtStartedAt")]
    public DateTime DtStartedAt { get; set; }

    [Column("dtSubmittedAt")]
    public DateTime? DtSubmittedAt { get; set; }

    [Column("intObtainedMarks")]
    public int IntObtainedMarks { get; set; }

    [Column("flagPassed")]
    public bool FlagPassed { get; set; }

    [Column("txtAttemptStatus")]
    [StringLength(20)]
    public string TxtAttemptStatus { get; set; } = null!;

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [ForeignKey("IntQuizId")]
    [InverseProperty("TrnQuizAttempts")]
    public virtual MstQuiz IntQuiz { get; set; } = null!;

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnQuizAttempts")]
    public virtual MstUser IntUser { get; set; } = null!;

    [InverseProperty("IntQuizAttempt")]
    public virtual ICollection<TrnQuizAnswer> TrnQuizAnswers { get; set; } = new List<TrnQuizAnswer>();
}
