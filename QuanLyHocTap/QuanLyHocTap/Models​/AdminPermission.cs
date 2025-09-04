using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class AdminPermission
{
    public int PermissionId { get; set; }

    public string? PermissionName { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<AdminRolePermission> AdminRolePermissions { get; set; } = new List<AdminRolePermission>();
}
