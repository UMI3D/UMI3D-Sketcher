using Intraverse.Common.Logging;
using System;

namespace Intraverse.Front
{
    public class FrontLogger : IGenericLogger
    {
        public void LogException(Exception exception, bool popUp = false)
            => UnityEngine.Debug.LogException(exception);

        void IGenericLogger.Log(string message, bool popUp)
            => DigitalTwinMaker.UI.SketchAPI.Log(message, DigitalTwinMaker.LOG_SEVERITY.Comment, popUp);

        void IGenericLogger.LogError(string message, bool popUp)
            => DigitalTwinMaker.UI.SketchAPI.Log(message, DigitalTwinMaker.LOG_SEVERITY.High, popUp);

        void IGenericLogger.LogWarning(string message, bool popUp)
            => DigitalTwinMaker.UI.SketchAPI.Log(message, DigitalTwinMaker.LOG_SEVERITY.Medium, popUp);
    }
}
