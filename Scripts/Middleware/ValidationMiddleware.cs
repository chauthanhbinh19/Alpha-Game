using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core.Service;

namespace Game.Middleware
{
    public interface IServicePayloadValidatable
    {
        IReadOnlyList<string> Validate();
    }

    public sealed class ValidationMiddleware : IMiddleware
    {
        public Task<object> InvokeAsync(ServiceContext context, ServiceDelegate next)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));
            if (next == null)
                throw new ArgumentNullException(nameof(next));

            IServicePayloadValidatable payload = context.Payload as IServicePayloadValidatable;
            if (payload != null)
            {
                IReadOnlyList<string> errors = payload.Validate();
                if (errors != null && errors.Count > 0)
                {
                    throw new ServiceValidationException(errors);
                }
            }

            return next(context);
        }
    }

    public sealed class ServiceValidationException : Exception
    {
        public IReadOnlyList<string> Errors { get; private set; }

        public ServiceValidationException(IReadOnlyList<string> errors)
            : base(string.Join("\n", errors))
        {
            Errors = errors;
        }
    }
}
