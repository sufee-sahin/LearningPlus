using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstMembershipPlans", Schema = "commerce")]
public partial class MstMembershipPlan
{
    [Key]
    [Column("intMembershipPlanID")]
    public int IntMembershipPlanId { get; set; }

    [Column("txtPlanName")]
    [StringLength(100)]
    public string TxtPlanName { get; set; } = null!;

    [Column("txtDescription")]
    [StringLength(500)]
    public string? TxtDescription { get; set; }

    [Column("decPrice", TypeName = "decimal(10, 2)")]
    public decimal DecPrice { get; set; }

    [Column("intDurationDays")]
    public int IntDurationDays { get; set; }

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

    [InverseProperty("IntMembershipPlan")]
    public virtual ICollection<TrnUserMembership> TrnUserMemberships { get; set; } = new List<TrnUserMembership>();
}
