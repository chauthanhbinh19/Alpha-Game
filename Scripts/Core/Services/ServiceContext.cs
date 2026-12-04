using System;
using System.Collections.Generic;

namespace Game.Core.Service
{
    public sealed class UserContext
    {
        public string UserId { get; set; }
        public string Role { get; set; }
        public int RoleLevel { get; set; }
        public bool HasResolvedRolePermissions { get; set; }
        public bool IsAuthenticated { get; set; }

        // Quyền bổ sung riêng cho tài khoản, nếu hệ thống cần.
        public HashSet<string> Permissions { get; set; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    }

    public sealed class ServiceContext
    {
        public string OperationName { get; set; }
        public object Payload { get; set; }
        public UserContext User { get; set; }

        public bool AllowAnonymous { get; set; }
        public string RequiredPermission { get; set; }

        public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;
    }
}
