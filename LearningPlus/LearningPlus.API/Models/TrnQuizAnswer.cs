using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnQuizAnswers", Schema = "assessment")]
public partial class TrnQuizAnswer
{
    [Key]
    [Column("intQuizAnswerID")]
    public int IntQuizAnswerId { get; set; }

    [Column("intQuizAttemptID")]
    public int IntQuizAttemptId { get; set; }

    [Column("intQuestionID")]
    public int IntQuestionId { get; set; }

    [Column("intOptionID")]
    public int? IntOptionId { get; set; }

    [Column("txtAnswerText")]
    public string? TxtAnswerText { get; set; }

    [Column("flagCorrect")]
    public bool? FlagCorrect { get; set; }

    [Column("intMarksAwarded")]
    public int IntMarksAwarded { get; set; }

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("dtLastModified")]
    public DateTime? DtLastModified { get; set; }

    [ForeignKey("IntOptionId")]
    [InverseProperty("TrnQuizAnswers")]
    public virtual MstQuestionOption? IntOption { get; set; }

    [ForeignKey("IntQuestionId")]
    [InverseProperty("TrnQuizAnswers")]
    public virtual MstQuestion IntQuestion { get; set; } = null!;

    [ForeignKey("IntQuizAttemptId")]
    [InverseProperty("TrnQuizAnswers")]
    public virtual TrnQuizAttempt IntQuizAttempt { get; set; } = null!;
}
