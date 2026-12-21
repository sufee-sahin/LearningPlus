using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnPayments", Schema = "commerce")]
public partial class TrnPayment
{
    [Key]
    [Column("intPaymentID")]
    public int IntPaymentId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("intEnrollmentID")]
    public int? IntEnrollmentId { get; set; }

    [Column("intUserMembershipID")]
    public int? IntUserMembershipId { get; set; }

    [Column("decAmount", TypeName = "decimal(10, 2)")]
    public decimal DecAmount { get; set; }

    [Column("txtPaymentStatus")]
    [StringLength(20)]
    public string TxtPaymentStatus { get; set; } = null!;

    [Column("txtPaymentMethod")]
    [StringLength(30)]
    public string? TxtPaymentMethod { get; set; }

    [Column("txtTransactionReference")]
    [StringLength(150)]
    public string? TxtTransactionReference { get; set; }

    [Column("dtPaymentDate")]
    public DateTime? DtPaymentDate { get; set; }

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("txtCreatedBy")]
    [StringLength(50)]
    public string TxtCreatedBy { get; set; } = null!;

    [ForeignKey("IntEnrollmentId")]
    [InverseProperty("TrnPayments")]
    public virtual TrnEnrollment? IntEnrollment { get; set; }

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnPayments")]
    public virtual MstUser IntUser { get; set; } = null!;

    [ForeignKey("IntUserMembershipId")]
    [InverseProperty("TrnPayments")]
    public virtual TrnUserMembership? IntUserMembership { get; set; }
}
