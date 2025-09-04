using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class Class
{
    public int ClassId { get; set; }

    public string? ClassName { get; set; }

    public string? Description { get; set; }

    public int TeacherId { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual ICollection<ClassStudent> ClassStudents { get; set; } = new List<ClassStudent>();

    public virtual ICollection<Discussion> Discussions { get; set; } = new List<Discussion>();

    public virtual User Teacher { get; set; } = null!;
}
