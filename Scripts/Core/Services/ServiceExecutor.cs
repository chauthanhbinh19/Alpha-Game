using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Middleware;


namespace Game.Core.Service
{
    public sealed class ServiceExecutor
    {
        public async Task<TResponse> ExecuteAsync<TResponse>(
            ServiceContext context,
            Func<Task<TResponse>> action,
            IEnumerable<IMiddleware> middlewares = null)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            ServiceDelegate pipeline = async ctx =>
            {
                TResponse response = await action();
                return (object)response;
            };

            if (middlewares != null)
            {
                List<IMiddleware> list = new List<IMiddleware>(middlewares);
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    IMiddleware middleware = list[i];
                    if (middleware == null)
                        continue;

                    ServiceDelegate next = pipeline;
                    pipeline = ctx => middleware.InvokeAsync(ctx, next);
                }
            }

            object result = await pipeline(context);
            if (result == null)
                return default(TResponse);

            if (result is TResponse typedResult)
                return typedResult;

            return (TResponse)result;
        }
    }
}
