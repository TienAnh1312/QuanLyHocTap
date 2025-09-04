using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class AdminRole
{
    public int AdminRoleId { get; set; }

    public string? RoleName { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<AdminRoleMapping> AdminRoleMappings { get; set; } = new List<AdminRoleMapping>();

    public virtual ICollection<AdminRolePermission> AdminRolePermissions { get; set; } = new List<AdminRolePermission>();
}
