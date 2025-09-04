using System;
using System.Collections.Generic;

namespace QuanLyHocTap.Models​;

public partial class UserRole
{
    public int UserRoleId { get; set; }

    public string? RoleName { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<UserRoleMapping> UserRoleMappings { get; set; } = new List<UserRoleMapping>();
}
