using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("trnCourseReviews", Schema = "learning")]
[Index("IntUserId", "IntCourseId", Name = "UQ_trnCourseReviews_User_Course", IsUnique = true)]
public partial class TrnCourseReview
{
    [Key]
    [Column("intReviewID")]
    public int IntReviewId { get; set; }

    [Column("intUserID")]
    public Guid IntUserId { get; set; }

    [Column("intCourseID")]
    public int IntCourseId { get; set; }

    [Column("intRating")]
    public int IntRating { get; set; }

    [Column("txtReview")]
    [StringLength(1000)]
    public string? TxtReview { get; set; }

    [Column("dtCreated")]
    public DateTime DtCreated { get; set; }

    [Column("dtLastModified")]
    public DateTime? DtLastModified { get; set; }

    [Column("flagActive")]
    public bool FlagActive { get; set; }

    [ForeignKey("IntCourseId")]
    [InverseProperty("TrnCourseReviews")]
    public virtual MstCourse IntCourse { get; set; } = null!;

    [ForeignKey("IntUserId")]
    [InverseProperty("TrnCourseReviews")]
    public virtual MstUser IntUser { get; set; } = null!;
}
