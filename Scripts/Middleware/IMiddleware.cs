using System.Threading.Tasks;
using Game.Core.Service;

namespace Game.Middleware
{
    public delegate Task<object> ServiceDelegate(ServiceContext context);

    public interface IMiddleware
    {
        Task<object> InvokeAsync(ServiceContext context, ServiceDelegate next);
    }
}
