using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnRefreshTokens", Schema = "auth")]
[Index("TxtTokenHash", Name = "UQ_trnRefreshTokens_TokenHash", IsUnique = true)]
public partial class TrnRefreshToken
{
    [Key]
    [Column("intTokenID")]
    public int IntTokenId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("txtTokenHash")]
    [StringLength(512)]
    public string TxtTokenHash { get; set; } = null!;

    [Column("dtExpiresAt")]
    public DateTime DtExpiresAt { get; set; }

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("flagIsRevoked")]
    public bool FlagIsRevoked { get; set; }

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnRefreshTokens")]
    public virtual MstUser IntUser { get; set; } = null!;
}
