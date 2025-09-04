using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class AdminRoleMapping
{
    public int Id { get; set; }

    public int AdminId { get; set; }

    public int AdminRoleId { get; set; }

    public virtual Admin Admin { get; set; } = null!;

    public virtual AdminRole AdminRole { get; set; } = null!;
}
