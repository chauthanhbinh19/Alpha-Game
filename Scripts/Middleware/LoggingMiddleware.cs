using System;
using System.Threading.Tasks;
using Game.Core.Service;

namespace Game.Middleware
{
    public sealed class LoggingMiddleware : IMiddleware
    {
        private readonly Action<string> _logger;

        public LoggingMiddleware(Action<string> logger = null)
        {
            _logger = logger ?? (message => UnityEngine.Debug.Log(message));
        }

        public async Task<object> InvokeAsync(ServiceContext context, ServiceDelegate next)
        {
            DateTime started = DateTime.UtcNow;
            // Log("[START] " + context.OperationName);

            try
            {
                object result = await next(context);
                double elapsed = (DateTime.UtcNow - started).TotalMilliseconds;
                // Log("[SUCCESS] " + context.OperationName + " - " +
                //     elapsed.ToString("0.00") + " ms");
                return result;
            }
            catch (Exception exception)
            {
                double elapsed = (DateTime.UtcNow - started).TotalMilliseconds;
                Log("[ERROR] " + context.OperationName + " - " +
                    elapsed.ToString("0.00") + " ms - " + exception);
                throw;
            }
        }

        private void Log(string message)
        {
            _logger(message);
        }
    }
}
