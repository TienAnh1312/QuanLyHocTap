using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class AdminRolePermission
{
    public int Id { get; set; }

    public int AdminRoleId { get; set; }

    public int PermissionId { get; set; }

    public virtual AdminRole AdminRole { get; set; } = null!;

    public virtual AdminPermission Permission { get; set; } = null!;
}
