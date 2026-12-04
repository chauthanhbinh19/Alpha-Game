using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core.Service;

namespace Game.Middleware
{
    public enum RateLimitScope
    {
        Global,
        PerService
    }

    // Client-side throttle to prevent accidental bursts from Unity service calls.
    public sealed class RateLimitMiddleware : IMiddleware
    {
        private sealed class Window
        {
            public DateTime StartedAtUtc;
            public int Count;
        }

        private readonly object _lock = new object();
        private readonly Dictionary<string, Window> _windows =
            new Dictionary<string, Window>();

        private readonly int _maxRequests;
        private readonly TimeSpan _windowDuration;
        private readonly RateLimitScope _scope;

        public RateLimitMiddleware(
            int maxRequests,
            TimeSpan windowDuration,
            RateLimitScope scope = RateLimitScope.PerService)
        {
            if (maxRequests < 1) throw new ArgumentOutOfRangeException(nameof(maxRequests));
            if (windowDuration <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(windowDuration));
            if (scope != RateLimitScope.Global && scope != RateLimitScope.PerService)
                throw new ArgumentOutOfRangeException(nameof(scope));

            _maxRequests = maxRequests;
            _windowDuration = windowDuration;
            _scope = scope;
        }

        public Task<object> InvokeAsync(ServiceContext context, ServiceDelegate next)
        {
            string userId = context.User != null &&
                            !string.IsNullOrWhiteSpace(context.User.UserId)
                ? context.User.UserId
                : "anonymous";

            string key = GetWindowKey(userId, context.OperationName);
            DateTime now = DateTime.UtcNow;

            lock (_lock)
            {
                Window window;
                if (!_windows.TryGetValue(key, out window) ||
                    now - window.StartedAtUtc >= _windowDuration)
                {
                    window = new Window { StartedAtUtc = now, Count = 0 };
                    _windows[key] = window;
                }

                if (window.Count >= _maxRequests)
                {
                    throw new InvalidOperationException(
                        _scope == RateLimitScope.Global
                            ? "Bạn thao tác quá nhanh. Vui lòng thử lại sau."
                            : "Bạn thao tác quá nhanh với dịch vụ này. Vui lòng thử lại sau.");
                }

                window.Count++;
            }

            return next(context);
        }

        private string GetWindowKey(string userId, string operationName)
        {
            if (_scope == RateLimitScope.Global)
                return "global:" + userId;

            string serviceName = GetServiceName(operationName);
            return "service:" + userId + ":" + serviceName;
        }

        private static string GetServiceName(string operationName)
        {
            if (string.IsNullOrWhiteSpace(operationName))
                return "unknown";

            int separatorIndex = operationName.IndexOf('.');
            return separatorIndex > 0
                ? operationName.Substring(0, separatorIndex)
                : operationName;
        }
    }
}
