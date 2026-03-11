using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.utils
{
    public interface ITaskDelayer
    {
        Task Delay(int milliseconds, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Used to delay tasks. Required for mocking.
    /// </summary>
    public class TaskDelayer : ITaskDelayer
    {
        private const float MILLISECONDS_PER_SECOND = 1000;

        public async Task Delay(int milliseconds, CancellationToken cancellationToken = default)
        {

#if UNITY_6000_0_OR_NEWER
            await UnityEngine.Awaitable.WaitForSecondsAsync(milliseconds / MILLISECONDS_PER_SECOND, cancellationToken);
#else
            await Task.Delay(milliseconds, cancellationToken);
#endif
        }
    }
}