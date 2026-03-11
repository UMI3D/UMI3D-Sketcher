
using System;

namespace Intraverse.Common.Logging
{
    public interface IGenericLogger
    {
        /// <summary>
        /// Log an end user info message.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="popUp"></param>
        public void Log(string message, bool popUp = false);

        /// <summary>
        /// Log an end user error message.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="popUp"></param>
        public void LogError(string message, bool popUp = false);

        /// <summary>
        /// Log an end user info message.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="popUp"></param>
        public void LogWarning(string message, bool popUp = false);

        /// <summary>
        /// Log an exception as is.
        /// </summary>
        /// <param name="exception"></param>
        /// <param name="popUp"></param>
        public void LogException(Exception exception, bool popUp = false);
    }
}
