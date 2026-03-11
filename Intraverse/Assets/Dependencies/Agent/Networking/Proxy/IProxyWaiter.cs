using System;
using System.Threading.Tasks;

namespace com.inetum.agent.networking.proxy
{
    /// <summary>
    /// Wait for the proxy to be initialized before performing any operations that require it.
    /// </summary>
    public interface IProxyWaiter
    {
        /// <summary>
        /// Indicates whether the proxy has been initialized and is ready for use.
        /// </summary>
        bool IsInitialized { get; }

        /// <summary>
        /// Cancels the waiting process for the specified callback.
        /// </summary>
        /// <param name="callback">The callback to be removed from the waiting list.</param>
        void CancelWaitForProxyInit(Action callback);

        /// <summary>
        /// Registers a callback to be invoked when the proxy is initialized.
        /// </summary>
        /// <param name="callback">The callback to be executed upon proxy initialization.</param>
        void WaitForProxyInit(Action callback);

        /// <summary>
        /// Asynchronously waits for the proxy to be initialized.
        /// </summary>
        /// <returns>A task that completes when the proxy is initialized.</returns>
        Task WaitForProxyInitAsync();
    }
}