using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnDoubtReplies", Schema = "discussion")]
public partial class TrnDoubtReply
{
    [Key]
    [Column("intDoubtReplyID")]
    public int IntDoubtReplyId { get; set; }

    [Column("intDoubtID")]
    public int IntDoubtId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("txtReply")]
    public string TxtReply { get; set; } = null!;

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("dtLastModified")]
    public DateTime? DtLastModified { get; set; }

    [Column("flagActive")]
    public bool FlagActive { get; set; }

    [ForeignKey("IntDoubtId")]
    [InverseProperty("TrnDoubtReplies")]
    public virtual TrnDoubt IntDoubt { get; set; } = null!;

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnDoubtReplies")]
    public virtual MstUser IntUser { get; set; } = null!;
}
