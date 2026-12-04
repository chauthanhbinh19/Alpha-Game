using System.Collections.Generic;
using Game.Core.Service;

namespace Game.Core.Permissions
{
    public class PermissionManager
    {
        public bool HasPermission(UserContext user, string permission)
        {
            if (user == null || !user.IsAuthenticated)
                return false;

            if (string.IsNullOrWhiteSpace(permission))
                return false;

            if (user.HasResolvedRolePermissions)
                return user.Permissions != null && user.Permissions.Contains(permission);

            if (user.Role == Roles.SUPER_ADMIN)
                return true;

            // 1. Kiểm tra quyền theo role
            RoleDefinition role = Roles.Get(user.Role);
            if (role != null && role.Permissions != null && role.Permissions.Contains(permission))
                return true;

            // 2. Kiểm tra quyền gán thêm trực tiếp cho user
            if (user.Permissions != null && user.Permissions.Contains(permission))
                return true;

            return false;
        }

        public bool HasLevel(UserContext user, int requiredLevel)
        {
            if (user == null || !user.IsAuthenticated)
                return false;

            if (user.HasResolvedRolePermissions)
                return user.RoleLevel >= requiredLevel;

            RoleDefinition role = Roles.Get(user.Role);
            return role != null && role.Level >= requiredLevel;
        }

        public int GetLevel(UserContext user)
        {
            if (user == null)
                return -1;

            if (user.HasResolvedRolePermissions)
                return user.RoleLevel;

            RoleDefinition role = Roles.Get(user.Role);
            return role != null ? role.Level : -1;
        }

        public bool CanManage(UserContext actor, UserContext target)
        {
            if (actor == null || target == null)
                return false;

            return HasLevel(actor, 1) && GetLevel(actor) > GetLevel(target);
        }
    }
}