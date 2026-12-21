using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstCourseSections", Schema = "course")]
public partial class MstCourseSection
{
    [Key]
    [Column("intSectionID")]
    public int IntSectionId { get; set; }

    [Column("intCourseID")]
    public int IntCourseId { get; set; }

    [Column("txtSectionName")]
    [StringLength(150)]
    public string TxtSectionName { get; set; } = null!;

    [Column("txtDescription")]
    [StringLength(500)]
    public string? TxtDescription { get; set; }

    [Column("intSequenceNo")]
    public int IntSequenceNo { get; set; }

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

    [ForeignKey("IntCourseId")]
    [InverseProperty("MstCourseSections")]
    public virtual MstCourse IntCourse { get; set; } = null!;

    [InverseProperty("IntSection")]
    public virtual ICollection<MstLesson> MstLessons { get; set; } = new List<MstLesson>();
}
