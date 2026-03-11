using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Controller.Node.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// This class manages all <see cref="AbstractProcessOperation"/>.
/// </summary>
public static class ProcessOperationManager
{
    #region Fields

    /// <summary>
    /// Connector used for all AbstractManipulationComponent and ProcessManagerComponent.
    /// </summary>
    private static readonly ManipulationDataConnector connector = null;
    private const string connectorName = "_ManipulationLibraryConnector_";

    /// <summary>
    /// Stores all operations (the key is AbstractProcessOperation.Id).
    /// </summary>
    private static readonly Dictionary<string, AbstractProcessOperation> operations = new Dictionary<string, AbstractProcessOperation>();
    private static readonly Dictionary<string, List<System.Action<OperationError>>> errorsSuscribers = new Dictionary<string, List<System.Action<OperationError>>>();
    private static readonly Dictionary<string, List<System.Action>> successSuscribers = new Dictionary<string, List<System.Action>>();

    // ActionLog csv names

    public static string[] OperationTestLogHeaders = { "Id", "Trigger Id", "Error Message", "Operation Name", "Error Level", "Time" };
    public static string OperationTestLog { get; } = "OperationTest";
    public static int OperationTestLogCount = 0;

    public static string[] OperationLogHeaders = { "Id", "User Id", "Asset Label", "Operation Name", "Operation Id", "Trigger Id", "Time", "Allowed" };
    public static string OperationLog { get; } = "Operation";
    public static int OperationLogCount = 0;
    public static int TriggerIdCount = 0;

    public delegate void OperationEvent(string operationId, string triggerId, ulong userId);
    public static event OperationEvent OnOperationDoneEvent;

    public delegate void OnOperationDeletedDelegate(string operationId);
    public static event OnOperationDeletedDelegate OnOperationDeleted;

    #endregion

    #region Static Methods

    /// <summary>
    /// Register an operation.
    /// </summary>
    /// <param name="op"></param>
    internal static void RegisterOperation(AbstractProcessOperation op)
    {
        if (!ContainOperation(op.Id))
        {
            operations.Add(op.Id, op);
            op.OnOperationDone += OnOperationDone;
        }
        else
            Debug.LogError("Operation " + op.name + " can not be registered because there is already an operation registered with the same id : " + op.Id);
    }

    /// <summary>
    /// Unregister an operation.
    /// </summary>
    /// <param name="name"></param>
    internal static void UnRegisterOperation(string id)
    {
        if (ContainOperation(id))
        {
            AbstractProcessOperation operation = operations[id];
            operation.OnOperationDone -= OnOperationDone;
            operations.Remove(id);

            if (successSuscribers.ContainsKey(id))
            {
                successSuscribers.Remove(id);
            }
            if (errorsSuscribers.ContainsKey(id))
            {
                errorsSuscribers.Remove(id);
            }

            OnOperationDeleted?.Invoke(id);
        }
        else
        {
            Debug.LogError("Operation can not be unregistered because there isno operation named " + id);
        }
    }

    /// <summary>
    /// Checks if an operation with an id has been registered.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public static bool ContainOperation(string id)
    {
        return operations.ContainsKey(id);
    }

    /// <summary>
    /// Checks if an operation with a name has been registered.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public static bool ContainOperationWithName(string name)
    {
        return operations.Values.ToList().Find(op => op.name == name) != null;
    }

    /// <summary>
    /// Returns a unique id for an AbstractManipualtionOperation
    /// </summary>
    /// <returns></returns>
    public static string GenerateOperationId()
    {
        int idPossibilities = 100000000;

        if (operations.Count == idPossibilities)
        {
            throw new System.NotImplementedException("This application is not made to support more than " + idPossibilities + " ManipualtionPperations");
        }

        string id = UnityEngine.Random.Range(0, idPossibilities).ToString();

        while (operations.ContainsKey(id))
            id = UnityEngine.Random.Range(0, idPossibilities).ToString();

        return id;
    }

    /// <summary>
    /// Returns a unique name for an operation, based on <paramref name="baseName"/>.
    /// </summary>
    /// <param name="baseName"></param>
    /// <returns></returns>
    public static string GetUniqueOperationName(string baseName)
    {
        if (operations.Values.ToList().Find(o => o.name == baseName) == null)
        {
            return baseName;
        }

        int i = 1;
        string res;
        var opList = operations.Values.ToList();
        do
        {
            res = baseName + "_" + i.ToString();
            i++;
        } while (opList.Find(o => o.name == res) != null);

        PlayAPI.Log("There is already a manipualtion with this name :" + baseName + ". Renamed to " + res + ".", LOG_SEVERITY.Medium);
        return res;
    }

    /// <summary>
    /// Returns all registered operation names.
    /// </summary>
    /// <returns></returns>
    public static List<string> GetAllOperationNames()
    {
        var res = new List<string>();

        foreach (AbstractProcessOperation op in operations.Values)
        {
            res.Add(op.name);
        }

        return res;
    }

    /// <summary>
    /// Returns all possible operations in the project        
    /// <returns>(operation.id, operation.name)</returns>
    public static List<(string, string)> GetAllOperations()
    {
        var res = new List<(string, string)>();

        foreach (AbstractProcessOperation op in operations.Values)
        {
            res.Add((op.Id, op.name));
        }

        return res;
    }

    public static AbstractProcessOperation GetOperationWithId(string operationId)
    {
        if (operations.ContainsKey(operationId))
            return operations[operationId];
        return null;
    }

    private static int triggerId = 0;

    private static void OnOperationDone(AbstractProcessOperation operation, ulong userId)
    {
        PlayAPI.Log(operation.name + " is done !", LOG_SEVERITY.Comment);    

        OnOperationDoneEvent?.Invoke(operation.Id, triggerId.ToString(), userId);
        triggerId++;

        if (successSuscribers.ContainsKey(operation.Id))
        {
            foreach (Action onSucess in successSuscribers[operation.Id])
                onSucess.Invoke();
        }
    }

    /// <summary>
    /// Sets a callback when operation named operationName triggers a success.
    /// </summary>
    /// <param name="operationName"></param>
    /// <param name="onError"></param>
    public static void ListenToOperationDone(string operationId, System.Action onSuccess)
    {
        if (ContainOperation(operationId))
        {
            if (successSuscribers.ContainsKey(operationId))
            {
                successSuscribers[operationId].Add(onSuccess);
            }
            else
            {
                successSuscribers.Add(operationId, new List<System.Action> { onSuccess });
            }
        }
    }

    public static void StopListeningToOperationDone(string operationId, System.Action onSuccess)
    {
        if (ContainOperation(operationId))
        {
            if (successSuscribers.ContainsKey(operationId))
                successSuscribers[operationId].Remove(onSuccess);
        }
    }

    /// <summary>
    /// Sets a callback when operation named operationName triggers an error.
    /// </summary>
    /// <param name="operationId"></param>
    /// <param name="onError"></param>
    public static void ListenToOperationError(string operationId, System.Action<OperationError> onError)
    {
        if (ContainOperationWithName(operationId))
        {
            if (errorsSuscribers.ContainsKey(operationId))
            {
                errorsSuscribers[operationId].Add(onError);
            }
            else
            {
                errorsSuscribers.Add(operationId, new List<System.Action<OperationError>> { onError });
            }
        }
    }

    public static void StopListeningToOperationDone(string operationId, System.Action<OperationError> onError)
    {
        if (ContainOperation(operationId))
        {
            errorsSuscribers[operationId].Remove(onError);
        }
    }

    #region Specific Methods for Manipulations


    /// <summary>
    /// Provides a connector for the manipulation library.
    /// </summary>
    /// <returns></returns>
    public static ManipulationDataConnector ProvideConnector()
    {
        var connector = ConnectorManager.Instance.GetConnector(connectorName) as ManipulationDataConnector;

        if (connector == null)
        {
            errorsSuscribers.Clear();
            successSuscribers.Clear();

            PlayAPI.CreateConnector("ManipulationDataConnector", connectorName, "", new ManipulationDataConnectorInfo(connectorName));
            connector = ConnectorManager.Instance.GetConnector(connectorName) as ManipulationDataConnector;
        }

        return connector;
    }

    /// <summary>
    /// If exists, returns a Generic Thing
    /// </summary>
    /// <returns></returns>
    public static GenericThing GetThing(string name)
    {
        return ProvideConnector().GetThing(name);
    }

    private static readonly List<OperationError> operationTests = new List<OperationError>();

    public static void OnOperationBegin()
    {
        operationTests.Clear();
    }

    public static void OnOperationEnd(AbstractManipulationOperation operation, bool allowed)
    {
        if (operation.manipulation.user == null)
            return;

        string triggerID = TriggerIdCount.ToString();
        TriggerIdCount++;
        string time = ActionLog.PrepareDouble(ActionLog.ConvertToUnixTimestamp(System.DateTime.Now));

        string opLogId = OperationLogCount.ToString();
        OperationLogCount++;

        ActionLog.Log(OperationLog, ref OperationLogHeaders,
            opLogId,
            ActionLog.PrepareString(operation.manipulation.user.Id(), false, false),
            ActionLog.PrepareString((operation.manipulation.GetCollection() as AbstractAsset)?.Label ?? "", true, true),
            ActionLog.PrepareString(operation.name, true, true),
            ActionLog.PrepareString(operation.Id, true, true),
            triggerID,
            time,
            ActionLog.PrepareString(allowed ? "Allowed" : "Not Allowed", false, false));

        foreach (OperationError error in operationTests)
        {
            string id = OperationTestLogCount.ToString();
            OperationTestLogCount++;

            ActionLog.Log(OperationTestLog, ref OperationTestLogHeaders,
                id,
                triggerID,
                time,
                ActionLog.PrepareString(error.testName, true, true),
                ActionLog.PrepareString(error.errorLevel.ToString(), false, false),
                ActionLog.PrepareString(error.errorMessage, true, true));
        }

        operationTests.Clear();
    }

    /// <summary>
    /// NOtifies all suscribers that an error happens with an operation
    /// </summary>
    /// <param name="operationId"></param>
    /// <param name="error"></param>
    public static void NotifyError(string operationId, OperationError error)
    {
        PlayAPI.Log(error.operationName + " : " + error.testName + " failed. " + error.errorMessage, LOG_SEVERITY.Medium);

        operationTests.Add(error);

        if (errorsSuscribers.ContainsKey(operationId))
        {
            foreach (Action<OperationError> onError in errorsSuscribers[operationId])
                onError.Invoke(error);
        }
    }

    public static void NotifySuccess(OperationError error)
    {
        operationTests.Add(error);
    }


    #endregion

    #endregion
}

public interface IManipulationObserver
{
    void OnOperationSucceeded();

    void OnOperationFailed();
}

public class OperationError
{
    public string operationName;

    public string testName;

    public ErrorLevel errorLevel;

    public string errorMessage;
}