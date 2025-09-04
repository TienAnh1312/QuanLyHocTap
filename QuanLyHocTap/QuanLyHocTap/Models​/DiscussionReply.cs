using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class DiscussionReply
{
    public int ReplyId { get; set; }

    public int DiscussionId { get; set; }

    public int UserId { get; set; }

    public string? Content { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Discussion Discussion { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
