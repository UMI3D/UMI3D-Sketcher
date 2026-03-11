using com.inetum.agent.utils.logging;

using System;

namespace Intraverse.GraphEditor.AI
{
    public class ConsoleLoggerService : ILogger
    {
        public void Log(string message)
        {
#if UNITY_REFERENCES
            UnityEngine.Debug.Log(message);
#else
            Console.WriteLine(message);
#endif
        }

        public void LogError(string message)
        {
#if UNITY_REFERENCES
            UnityEngine.Debug.LogError("Error : " + message);
#else
            Console.WriteLine("Error : " + message);    
#endif
        }

        public void LogWarning(string message)
        {
#if UNITY_REFERENCES
            UnityEngine.Debug.LogWarning("Warning : " + message);
#else
            Console.WriteLine("Warning : " + message);
#endif
        }

        public void LogException(Exception exception)
        {
#if UNITY_REFERENCES
            UnityEngine.Debug.LogException(exception);
#else
            Console.WriteLine($"Exception : {exception.Message}\n{exception.InnerException}\n{exception.StackTrace}");
#endif
        }
    }
}