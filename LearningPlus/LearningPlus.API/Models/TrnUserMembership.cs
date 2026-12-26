using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnUserMemberships", Schema = "commerce")]
public partial class TrnUserMembership
{
    [Key]
    [Column("intUserMembershipID")]
    public int IntUserMembershipId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("intMembershipPlanID")]
    public int IntMembershipPlanId { get; set; }

    [Column("dtStartDate")]
    public DateTime DtStartDate { get; set; }

    [Column("dtEndDate")]
    public DateTime DtEndDate { get; set; }

    [Column("flagActive")]
    public bool FlagActive { get; set; }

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

    [ForeignKey("IntMembershipPlanId")]
    [InverseProperty("TrnUserMemberships")]
    public virtual MstMembershipPlan IntMembershipPlan { get; set; } = null!;

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnUserMemberships")]
    public virtual MstUser IntUser { get; set; } = null!;

    [InverseProperty("IntUserMembership")]
    public virtual ICollection<TrnPayment> TrnPayments { get; set; } = new List<TrnPayment>();
}
