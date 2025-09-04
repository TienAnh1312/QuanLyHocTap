using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class Discussion
{
    public int DiscussionId { get; set; }

    public int ClassId { get; set; }

    public int UserId { get; set; }

    public string? Content { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual ICollection<DiscussionReply> DiscussionReplies { get; set; } = new List<DiscussionReply>();

    public virtual User User { get; set; } = null!;
}
