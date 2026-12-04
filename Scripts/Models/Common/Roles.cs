using System;
using System.Collections.Generic;

public class Roles
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; }
    public string Description { get; set; }
    public RoleScope Scope { get; set; } = RoleScope.Player;
    public int Level { get; set; }
    public bool IsSystem { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<Permission> Permissions { get; set; } = new List<Permission>();
    public List<RolePermissions> RolePermissions { get; set; } = new List<RolePermissions>();
}
