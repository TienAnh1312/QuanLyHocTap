using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class UpdateLog
{
    public int LogId { get; set; }

    public string? TableName { get; set; }

    public int? RecordId { get; set; }

    public string? FieldName { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
