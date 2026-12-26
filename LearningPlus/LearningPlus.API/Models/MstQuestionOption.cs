using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstQuestionOptions", Schema = "assessment")]
public partial class MstQuestionOption
{
    [Key]
    [Column("intOptionID")]
    public int IntOptionId { get; set; }

    [Column("intQuestionID")]
    public int IntQuestionId { get; set; }

    [Column("txtOptionText")]
    [StringLength(500)]
    public string TxtOptionText { get; set; } = null!;

    [Column("flagCorrect")]
    public bool FlagCorrect { get; set; }

    [Column("intSequenceNo")]
    public int IntSequenceNo { get; set; }

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("txtCreatedBy")]
    [StringLength(50)]
    public string TxtCreatedBy { get; set; } = null!;

    [Column("flagActive")]
    public bool FlagActive { get; set; }

    [ForeignKey("IntQuestionId")]
    [InverseProperty("MstQuestionOptions")]
    public virtual MstQuestion IntQuestion { get; set; } = null!;

    [InverseProperty("IntOption")]
    public virtual ICollection<TrnQuizAnswer> TrnQuizAnswers { get; set; } = new List<TrnQuizAnswer>();
}
