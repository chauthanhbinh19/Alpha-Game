using System;
using System.Threading.Tasks;
using Game.Core.Service;
using Game.Core.Permissions;

namespace Game.Middleware
{
    public sealed class AuthorizationMiddleware : IMiddleware
    {
        private readonly PermissionManager _permissionManager;

        public AuthorizationMiddleware(PermissionManager permissionManager)
        {
            _permissionManager = permissionManager ??
                throw new ArgumentNullException(nameof(permissionManager));
        }

        public Task<object> InvokeAsync(ServiceContext context, ServiceDelegate next)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));
            if (next == null)
                throw new ArgumentNullException(nameof(next));

            if (context.AllowAnonymous || string.IsNullOrWhiteSpace(context.RequiredPermission))
                return next(context);

            if (context.User == null ||
                !context.User.IsAuthenticated ||
                string.IsNullOrWhiteSpace(context.User.UserId))
            {
                throw new UnauthorizedAccessException("Bạn cần đăng nhập.");
            }

            if (!_permissionManager.HasPermission(context.User, context.RequiredPermission))
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền: " + context.RequiredPermission);
            }

            return next(context);
        }
    }
}
