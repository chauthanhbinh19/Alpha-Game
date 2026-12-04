using System;
using System.Threading.Tasks;
using Game.Core.Service;

namespace Game.Middleware
{
    public sealed class AuthenticationMiddleware : IMiddleware
    {
        public Task<object> InvokeAsync(ServiceContext context, ServiceDelegate next)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));
            if (next == null)
                throw new ArgumentNullException(nameof(next));

            if (context.AllowAnonymous)
                return next(context);

            bool hasValidUser = context.User != null &&
                                context.User.IsAuthenticated &&
                                !string.IsNullOrWhiteSpace(context.User.UserId);

            if (!hasValidUser)
            {
                throw new UnauthorizedAccessException("Bạn cần đăng nhập để thực hiện thao tác này.");
            }

            return next(context);
        }
    }
}
