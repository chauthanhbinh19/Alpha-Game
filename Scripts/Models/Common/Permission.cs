using System;
using System.Collections.Generic;

public class Permission
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string QualifiedCode
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Code))
                return string.Empty;

            return Code.IndexOf('.') >= 0 || string.IsNullOrWhiteSpace(Module)
                ? Code.Trim()
                : Module.Trim() + "." + Code.Trim();
        }
    }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<RolePermissions> RolePermissions { get; set; } = new List<RolePermissions>();
}