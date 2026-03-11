using System;
using System.Threading.Tasks;

namespace com.inetum.agent.utils
{
    public static class ExceptionUtils
    {
        public static bool IsCancellationException(Exception e)
        {
            return (e is AggregateException && e.InnerException is OperationCanceledException or TaskCanceledException)
                    || e is OperationCanceledException or TaskCanceledException;
        }
    }
}