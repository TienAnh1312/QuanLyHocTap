using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class Submission
{
    public int SubmissionId { get; set; }

    public int AssignmentId { get; set; }

    public int StudentId { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public bool? IsLate { get; set; }

    public int? VersionNumber { get; set; }

    public bool? IsLatest { get; set; }

    public decimal? Grade { get; set; }

    public string? Feedback { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual User Student { get; set; } = null!;

    public virtual ICollection<SubmissionFile> SubmissionFiles { get; set; } = new List<SubmissionFile>();
}
