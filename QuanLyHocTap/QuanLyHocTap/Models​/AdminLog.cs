using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class AdminLog
{
    public int LogId { get; set; }

    public int AdminId { get; set; }

    public string? Action { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Admin Admin { get; set; } = null!;
}
