using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Models;

[Table("mstCategories", Schema = "course")]
public partial class MstCategory
{
    [Key]
    [Column("intCategoryID")]
    public int IntCategoryId { get; set; }

    [Column("txtCategoryName")]
    [StringLength(100)]
    public string TxtCategoryName { get; set; } = null!;

    [Column("txtDescription")]
    [StringLength(500)]
    public string? TxtDescription { get; set; }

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

    [InverseProperty("IntCategory")]
    public virtual ICollection<MstCourse> MstCourses { get; set; } = new List<MstCourse>();
}
