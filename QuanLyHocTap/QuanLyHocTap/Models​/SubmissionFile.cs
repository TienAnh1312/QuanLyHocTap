using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class SubmissionFile
{
    public int FileId { get; set; }

    public int SubmissionId { get; set; }

    public string? FileUrl { get; set; }

    public string? FileName { get; set; }

    public DateTime? UploadedAt { get; set; }

    public virtual Submission Submission { get; set; } = null!;
}
