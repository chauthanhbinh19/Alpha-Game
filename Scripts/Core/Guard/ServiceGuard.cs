using System;
using System.Threading;
using System.Threading.Tasks;
using Game.Core.Permissions;
using Game.Core.Service;
using Game.Middleware;

namespace Game.Core
{
    public sealed class ServiceGuard
    {
        private readonly ServiceExecutor _executor = new ServiceExecutor();
        private readonly IMiddleware[] _pipeline;
        private readonly Func<UserContext> _currentUser;
        private readonly PermissionManager _permissions;
        private readonly AsyncLocal<int> _userBootstrapDepth = new AsyncLocal<int>();

        public string CurrentUserId
        {
            get
            {
                UserContext user = _currentUser();
                return user != null ? user.UserId : null;
            }
        }

        public ServiceGuard(
            Func<UserContext> currentUser,
            PermissionManager permissions,
            RateLimitScope rateLimitScope = RateLimitScope.PerService)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _permissions = permissions ?? throw new ArgumentNullException(nameof(permissions));

            _pipeline = new IMiddleware[]
            {
                new LoggingMiddleware(UnityEngine.Debug.Log),
                new AuthenticationMiddleware(),
                new AuthorizationMiddleware(permissions),
                new RateLimitMiddleware(
                    50,
                    TimeSpan.FromSeconds(5),
                    rateLimitScope),
                new ValidationMiddleware()
            };
        }

        // A null permission means the operation only requires an authenticated user.
        public Task<T> RunAsync<T>(
            string operationName,
            string permission,
            Func<Task<T>> action,
            object payload = null,
            bool allowAnonymous = false)
        {
            var context = new ServiceContext
            {
                OperationName = operationName,
                RequiredPermission = permission,
                Payload = payload,
                User = _currentUser(),
                AllowAnonymous = allowAnonymous
            };

            return _executor.ExecuteAsync(context, action, _pipeline);
        }

        public Task<T> RunForUserAsync<T>(
            string operationName,
            string targetUserId,
            string permission,
            Func<Task<T>> action,
            object payload = null)
        {
            if (_userBootstrapDepth.Value > 0)
                return RunAsync(operationName, null, action, payload, true);

            DemandUserAccess(targetUserId);
            return RunAsync(operationName, permission, action, payload);
        }

        internal Task<T> RunUserBootstrapAsync<T>(
            string operationName,
            Func<Task<T>> action,
            object payload = null)
        {
            return RunInUserBootstrapScopeAsync(operationName, action, payload, true);
        }

        internal Task<T> RunForUserAuthenticationAsync<T>(
            string operationName,
            string targetUserId,
            Func<Task<T>> action,
            object payload = null)
        {
            DemandUserAccess(targetUserId);
            return RunInUserBootstrapScopeAsync(operationName, action, payload, false);
        }

        public T RunSync<T>(
            string operationName,
            string permission,
            Func<T> action,
            object payload = null,
            bool allowAnonymous = false)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            var context = new ServiceContext
            {
                OperationName = operationName,
                RequiredPermission = permission,
                Payload = payload,
                User = _currentUser(),
                AllowAnonymous = allowAnonymous
            };

            return _executor.ExecuteAsync(
                    context,
                    () => Task.FromResult(action()),
                    _pipeline)
                .GetAwaiter()
                .GetResult();
        }

        public void RunSync(
            string operationName,
            string permission,
            System.Action action,
            object payload = null,
            bool allowAnonymous = false)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            RunSync(operationName, permission, () =>
            {
                action();
                return true;
            }, payload, allowAnonymous);
        }

        public T RunForUserSync<T>(
            string operationName,
            string targetUserId,
            string permission,
            Func<T> action,
            object payload = null)
        {
            if (_userBootstrapDepth.Value > 0)
                return RunSync(operationName, null, action, payload, true);

            DemandUserAccess(targetUserId);
            return RunSync(operationName, permission, action, payload);
        }

        public void RunForUserSync(
            string operationName,
            string targetUserId,
            string permission,
            System.Action action,
            object payload = null)
        {
            if (_userBootstrapDepth.Value > 0)
            {
                RunSync(operationName, null, action, payload, true);
                return;
            }

            DemandUserAccess(targetUserId);
            RunSync(operationName, permission, action, payload);
        }

        public bool IsCurrentUser(string targetUserId)
        {
            UserContext user = _currentUser();
            return user != null
                && user.IsAuthenticated
                && !string.IsNullOrWhiteSpace(user.UserId)
                && string.Equals(user.UserId, targetUserId, StringComparison.Ordinal);
        }

        private void DemandUserAccess(string targetUserId)
        {
            UserContext user = _currentUser();
            if (user == null || !user.IsAuthenticated || string.IsNullOrWhiteSpace(user.UserId))
                throw new UnauthorizedAccessException("Bạn cần đăng nhập để truy cập dữ liệu người dùng.");

            if (string.IsNullOrWhiteSpace(targetUserId))
                throw new UnauthorizedAccessException("Thiếu userId cần kiểm tra quyền truy cập.");

            if (string.Equals(user.UserId, targetUserId, StringComparison.Ordinal))
                return;

            RoleDefinition playerRole = Game.Core.Permissions.Roles.Get(
                Game.Core.Permissions.Roles.PLAYER);
            int playerLevel = playerRole != null ? playerRole.Level : 0;
            if (_permissions.GetLevel(user) <= playerLevel)
            {
                throw new UnauthorizedAccessException(
                    "Bạn chỉ có thể truy cập dữ liệu của chính mình.");
            }
        }

        private async Task<T> RunInUserBootstrapScopeAsync<T>(
            string operationName,
            Func<Task<T>> action,
            object payload,
            bool allowAnonymous)
        {
            int previousDepth = _userBootstrapDepth.Value;
            _userBootstrapDepth.Value = previousDepth + 1;
            try
            {
                return await RunAsync(operationName, null, action, payload, allowAnonymous);
            }
            finally
            {
                _userBootstrapDepth.Value = previousDepth;
            }
        }
    }
}