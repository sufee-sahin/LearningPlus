using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstUsers", Schema = "auth")]
[Index("TxtEmail", Name = "UQ_mstUsers_Email", IsUnique = true)]
[Index("TxtMobileNo", Name = "UQ_mstUsers_MobileNo", IsUnique = true)]
public partial class MstUser
{
    [Key]
    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("txtFirstName")]
    [StringLength(50)]
    public string TxtFirstName { get; set; } = null!;

    [Column("txtLastName")]
    [StringLength(50)]
    public string? TxtLastName { get; set; }

    [Column("txtEmail")]
    [StringLength(150)]
    public string TxtEmail { get; set; } = null!;

    [Column("txtMobileNo")]
    [StringLength(15)]
    public string TxtMobileNo { get; set; } = null!;

    [Column("txtPasswordHash")]
    [StringLength(256)]
    public string TxtPasswordHash { get; set; } = null!;

    [Column("intRoleID")]
    public int IntRoleId { get; set; }

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("dtLastModified")]
    public DateTime? DtLastModified { get; set; }

    [Column("flagActive")]
    public bool FlagActive { get; set; }

    [ForeignKey("IntRoleId")]
    [InverseProperty("MstUsers")]
    public virtual MstRole IntRole { get; set; } = null!;

    [InverseProperty("IntUser")]
    public virtual ICollection<TrnRefreshToken> TrnRefreshTokens { get; set; } = new List<TrnRefreshToken>();
}
