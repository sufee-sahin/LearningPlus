using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstQuestions", Schema = "assessment")]
public partial class MstQuestion
{
    [Key]
    [Column("intQuestionID")]
    public int IntQuestionId { get; set; }

    [Column("intQuizID")]
    public int IntQuizId { get; set; }

    [Column("txtQuestionText")]
    public string TxtQuestionText { get; set; } = null!;

    [Column("txtQuestionType")]
    [StringLength(20)]
    public string TxtQuestionType { get; set; } = null!;

    [Column("intMarks")]
    public int IntMarks { get; set; }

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

    [ForeignKey("IntQuizId")]
    [InverseProperty("MstQuestions")]
    public virtual MstQuiz IntQuiz { get; set; } = null!;

    [InverseProperty("IntQuestion")]
    public virtual ICollection<MstQuestionOption> MstQuestionOptions { get; set; } = new List<MstQuestionOption>();

    [InverseProperty("IntQuestion")]
    public virtual ICollection<TrnQuizAnswer> TrnQuizAnswers { get; set; } = new List<TrnQuizAnswer>();
}
