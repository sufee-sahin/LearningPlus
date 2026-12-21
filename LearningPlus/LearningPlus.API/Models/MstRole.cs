using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstRoles", Schema = "auth")]
public partial class MstRole
{
    [Key]
    [Column("intRoleID")]
    public int IntRoleId { get; set; }

    [Column("txtRoleName")]
    [StringLength(20)]
    public string TxtRoleName { get; set; } = null!;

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

    [InverseProperty("IntRole")]
    public virtual ICollection<MstUser> MstUsers { get; set; } = new List<MstUser>();
}
