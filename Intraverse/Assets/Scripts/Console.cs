using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Dreamtime.Modding.Import;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DigitalTwinMaker
{
    public enum LOG_SEVERITY { Comment, Low, Medium, High };

    public class Console
    {
        public static string[] TechnicalLogHeader = { "Timestamp", "Severity", "Message", "Addon Id", "Addon Version" };
        public static string TechnicalLog { get; protected set; } = "Technical";


        /// <summary>
        /// Log a DTMLog (Writes in the Unity console if Editor, and print in ActionLog / Console)
        /// </summary>
        /// <param name="log">DTMLog to log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public static void Log(DTMLog log, bool popUp = false)
        {
            if (!Application.isBatchMode)
                Debug.Log("[" + log.logTime.ToString("yyyy-MM-dd HH:mm:ss.ff") + "] Log : " + log.GetMessage());

            if (ActionLog.Logging)
                ActionLog.Log("Technical", ref TechnicalLogHeader,
                    ActionLog.PrepareDouble(ActionLog.ConvertToUnixTimestamp(log.logTime)),
                    ActionLog.PrepareString(log.severity.ToString(), false, false),
                    ActionLog.PrepareString(log.GetMessage(), true, true),
                    ActionLog.PrepareString(log.addonId, true, true),
                    ActionLog.PrepareString(log.addonVersion, true, true));

            PlayAPI.OnConsoleLog(log, popUp);
        }

        #region Log

        /// <summary>
        /// Log a string message.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public static void Log(string message, LOG_SEVERITY severity, bool popUp = false)
        {
            Log(new DTMLog(message, severity), popUp);
        }

        /// <summary>
        /// Log a string message.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="addon">Addon where the message comes from.</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public static void Log(string message, LOG_SEVERITY severity, Addon addon, bool popUp = false)
        {
            Log(new DTMLog(message, severity, addon?.addonInfo?.addonId ?? "", addon?.addonInfo?.addonVersion ?? ""), popUp);
        }

        /// <summary>
        /// Log a string message.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="component">Component where the message comes from (use to get addon from it).</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public static void Log(string message, LOG_SEVERITY severity, AbstractComponent component, bool popUp = false)
        {
            Log(message, severity, ConnectorManager.Instance.GetConnector(component?.Information?.connector?.connectorId ?? null) as Addon, popUp);
        }

        #endregion

        #region LogError

        /// <summary>
        /// Log an error with a string message and a stacktrace.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="stackTrace">StackTrace to log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public static void LogError(string message, LOG_SEVERITY severity, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false)
        {
            Log(new DTMLogError(message, severity, stackTrace), popUp);
        }

        /// <summary>
        /// Log an error with a string message and a stacktrace, and an addon to get the id / version for logs.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="addon">Addon where the message comes from.</param>
        /// <param name="stackTrace">StackTrace to log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public static void LogError(string message, LOG_SEVERITY severity, Addon addon, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false)
        {
            Log(new DTMLogError(message, severity, stackTrace, addon?.addonInfo?.addonId ?? "", addon?.addonInfo?.addonVersion ?? ""), popUp);
        }

        /// <summary>
        /// Log an error with a string message and a stacktrace, and a component to get the addon where it's from.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="component">Component where the message comes from (use to get addon from it).</param>
        /// <param name="stackTrace">StackTrace to log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public static void LogError(string message, LOG_SEVERITY severity, AbstractComponent component, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false)
        {
            LogError(message, severity, ConnectorManager.Instance.GetConnector(component?.Information?.connector?.connectorId ?? null) as Addon, stackTrace, popUp);
        }

        #endregion
    }

    public interface IDreamtimeLogger
    {
        /// <summary>
        /// Log a DTMLog (Writes in the Unity console if Editor, and print in ActionLog / Console)
        /// </summary>
        /// <param name="log">DTMLog to log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public void Log(DTMLog log, bool popUp = false);

        #region Log

        /// <summary>
        /// Log a string message.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public void Log(string message, LOG_SEVERITY severity, bool popUp = false);

        /// <summary>
        /// Log a string message.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="addon">Addon where the message comes from.</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public void Log(string message, LOG_SEVERITY severity, Addon addon, bool popUp = false);

        /// <summary>
        /// Log a string message.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="component">Component where the message comes from (use to get addon from it).</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public void Log(string message, LOG_SEVERITY severity, AbstractComponent component, bool popUp = false);

        #endregion

        #region LogError

        /// <summary>
        /// Log an error with a string message and a stacktrace.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="stackTrace">StackTrace to log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public void LogError(string message, LOG_SEVERITY severity, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false);

        /// <summary>
        /// Log an error with a string message and a stacktrace, and an addon to get the id / version for logs.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="addon">Addon where the message comes from.</param>
        /// <param name="stackTrace">StackTrace to log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public void LogError(string message, LOG_SEVERITY severity, Addon addon, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false);

        /// <summary>
        /// Log an error with a string message and a stacktrace, and a component to get the addon where it's from.
        /// </summary>
        /// <param name="message">String message to log</param>
        /// <param name="severity">Severity of the log</param>
        /// <param name="component">Component where the message comes from (use to get addon from it).</param>
        /// <param name="stackTrace">StackTrace to log</param>
        /// <param name="popUp">Open a pop-up in the UI</param>
        public void LogError(string message, LOG_SEVERITY severity, AbstractComponent component, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false);

        #endregion
    }

    /// <summary>
    /// Instanciable proxy to use <see cref="Console"/> through an interface.
    /// </summary>
    public class ConsoleLogger : IDreamtimeLogger
    {
        /// <inheritdoc/>
        public void Log(DTMLog log, bool popUp = false)
        {
            Console.Log(log, popUp);
        }

        #region Log

        /// <inheritdoc/>
        public void Log(string message, LOG_SEVERITY severity, bool popUp = false)
        {
            Console.Log(message, severity, popUp);
        }

        /// <inheritdoc/>
        public void Log(string message, LOG_SEVERITY severity, Addon addon, bool popUp = false)
        {
            Console.Log(message, severity, addon, popUp);
        }

        /// <inheritdoc/>
        public void Log(string message, LOG_SEVERITY severity, AbstractComponent component, bool popUp = false)
        {
            Console.Log(message, severity, component, popUp);
        }

        #endregion

        #region LogError

        /// <inheritdoc/>
        public void LogError(string message, LOG_SEVERITY severity, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false)
        {
            Console.LogError(message, severity, stackTrace, popUp);
        }

        /// <inheritdoc/>
        public void LogError(string message, LOG_SEVERITY severity, Addon addon, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false)
        {
            Console.LogError(message, severity, addon, stackTrace, popUp);
        }

        /// <inheritdoc/>
        public void LogError(string message, LOG_SEVERITY severity, AbstractComponent component, System.Diagnostics.StackTrace stackTrace = null, bool popUp = false)
        {
            Console.LogError(message, severity, component, stackTrace, popUp);
        }

        #endregion
    }

    public class DTMLog
    {
        protected string message;
        public LOG_SEVERITY severity;
        public DateTime logTime;

        public string addonId;
        public string addonVersion;


        public DTMLog(string message, LOG_SEVERITY severity, string addonId = "", string addonVersion = "")
        {
            this.message = message;
            this.severity = severity;
            this.addonId = addonId;
            this.addonVersion = addonVersion;

            logTime = DateTime.Now;
        }

        public virtual string GetMessage()
        {
            return message;
        }
    }



    public class DTMLogError : DTMLog
    {
        public System.Diagnostics.StackTrace stackTrace;

        public DTMLogError(string message, LOG_SEVERITY severity, System.Diagnostics.StackTrace stackTrace = null, string addonId = "", string addonVersion = "")
            : base(message, severity, addonId, addonVersion)
        {
            this.stackTrace = ((stackTrace != null) ? stackTrace : new System.Diagnostics.StackTrace());
        }

        public override string GetMessage()
        {
            return base.GetMessage() + "\n" + stackTrace.ToString();
        }
    }

    #region Components

    public class MessageUnknownForComponent : DTMLog
    {
        private readonly AbstractComponentMessage componentMessage;
        private readonly AbstractComponent component;

        public MessageUnknownForComponent(AbstractComponentMessage message, AbstractComponent component, string addonId = "", string addonVersion = "")
            : base("Component couldn't understand the message.", LOG_SEVERITY.Low, addonId, addonVersion)
        {
            componentMessage = message;
            this.component = component;
        }

        public override string GetMessage()
        {
            return base.GetMessage() + "\n" + "Component : <b>" + component.GetType().ToString() + "</b>, message (<b>" + componentMessage.GetType().ToString() + "</b>) : <i>" + Gfi.Utils.Json.JsonUtility.Serialize(componentMessage) + "</i>";
        }
    }

    public class CanNotAddComponent : DTMLog
    {
        private readonly IEnumerable<AbstractComponent> Uncompatibles;
        private readonly IEnumerable<AbstractComponent> MissingDependencies;

        public CanNotAddComponent(IEnumerable<AbstractComponent> uncompatibles, IEnumerable<AbstractComponent> missingDependencies, string addonId = "", string addonVersion = "")
            : base("Not compatible with components or missing dependencies.", LOG_SEVERITY.Medium, addonId, addonVersion)
        {
            Uncompatibles = uncompatibles;
            MissingDependencies = missingDependencies;

            if (uncompatibles.Count() > 0 && missingDependencies.Count() > 0)
            {
                message = "Not compatible with Components : " + string.Join(", ", uncompatibles.Select((a) => "<b>" + a.GetType().ToString() + "</b>"))
                    + " and missing Dependencies : " + string.Join(", ", missingDependencies.Select((a) => "<b>" + a.GetType().ToString() + "</b>"));
            }
            else if (uncompatibles.Count() > 0)
            {
                message = "Not compatible with Components : " + string.Join(", ", uncompatibles.Select((a) => "<b>" + a.GetType().ToString() + "</b>"));
            }
            else if (missingDependencies.Count() > 0)
            {
                message = "Missing Dependencies : " + string.Join(", ", missingDependencies.Select((a) => "<b>" + a.GetType().ToString() + "</b>"));
            }
        }
    }

    public class CanNotRemoveWhileHavingDependents : DTMLog
    {
        private readonly IEnumerable<AbstractComponent> Dependencies;

        public CanNotRemoveWhileHavingDependents(IEnumerable<AbstractComponent> dependencies, string addonId = "", string addonVersion = "")
            : base("Cannot remove this component because it still has components (" + string.Join(", ", dependencies.Select((a) => "<b>" + a.GetType().ToString() + "</b>")) + ") depending on it.", LOG_SEVERITY.Medium, addonId, addonVersion)
        {
            Dependencies = dependencies;
        }
    }

    public class ShouldNotHaveReachThisLine : DTMLogError
    {
        public ShouldNotHaveReachThisLine(string message, System.Diagnostics.StackTrace stackTrace = null, string addonId = "", string addonVersion = "")
            : base(message, LOG_SEVERITY.High, stackTrace, addonId, addonVersion)
        {

        }
    }

    #endregion

    #region Layers

    public class LayerNotFound : DTMLog
    {
        public string layerName;

        public LayerNotFound(string layerName, string addonId = "", string addonVersion = "")
            : base("The layer <b>" + layerName + "</b> doesn't exist.", LOG_SEVERITY.Medium, addonId, addonVersion)
        {
            this.layerName = layerName;
        }
    }

    #endregion

    #region TwinPlayer

    public class MissingParameterUMI3D : DTMLog
    {
        private readonly string missing;

        public MissingParameterUMI3D(string nameUMI3D, string addonId = "", string addonVersion = "")
            : base("UMI3D Server can't be launched : ", LOG_SEVERITY.Low, addonId, addonVersion)
        {
            var lst = new List<string>();

            if (nameUMI3D == "") lst.Add("<b>Environment Name</b>");

            missing = string.Join(", ", lst);
        }

        public override string GetMessage()
        {
            return base.GetMessage() + missing + " not set.";
        }
    }

    #endregion
}