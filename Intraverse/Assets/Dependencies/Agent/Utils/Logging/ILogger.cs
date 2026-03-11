using System;

namespace com.inetum.agent.utils.logging
{
    public interface ILogger
    {
        void Log(string message);

        void LogWarning(string message);

        void LogError(string message);

        void LogException(Exception exception);
    }
}