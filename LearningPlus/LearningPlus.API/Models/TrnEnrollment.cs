using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnEnrollments", Schema = "commerce")]
public partial class TrnEnrollment
{
    [Key]
    [Column("intEnrollmentID")]
    public int IntEnrollmentId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("intCourseID")]
    public int IntCourseId { get; set; }

    [Column("dtEnrollmentDate")]
    public DateTime DtEnrollmentDate { get; set; }

    [Column("dtExpiryDate")]
    public DateTime? DtExpiryDate { get; set; }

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

    [ForeignKey("IntCourseId")]
    [InverseProperty("TrnEnrollments")]
    public virtual MstCourse IntCourse { get; set; } = null!;

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnEnrollments")]
    public virtual MstUser IntUser { get; set; } = null!;

    [InverseProperty("IntEnrollment")]
    public virtual ICollection<TrnPayment> TrnPayments { get; set; } = new List<TrnPayment>();
}
