using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Implementation.Controller;
using System.Collections.Generic;
using umi3d.edk;

/// <summary>
/// A process operation represents an action wich can be performed by a user in an environment.
/// They are managed by <see cref="ProcessOperationManager"/>.
/// </summary>
public abstract class AbstractProcessOperation : IInteractionWithHelper
{
    public delegate void OnOperationUpdatedDelegate(AbstractProcessOperation operation);
    public event OnOperationUpdatedDelegate OnOperationUpdated;

    public delegate void OnOperationDoneDelegate(AbstractProcessOperation operation, ulong userId);
    public event OnOperationDoneDelegate OnOperationDone;

    /// <summary>
    /// Event raised when operation is performed. Will replace <see cref="OnOperationDone"/> in the future.
    /// </summary>
    public ProcessOperationEvent OperationEvent { get; private set; }

    #region Fields

    /// <summary>
    /// Unique id.
    /// </summary>
    public string Id { get; private set; }

    /// <summary>
    /// Operation name (unique)
    /// </summary>
    public string name { get; private set; } = string.Empty;

    #endregion

    #region Methods

    /// <summary>
    /// Constructor from a message.
    /// </summary>
    /// <param name="msg"></param>
    public AbstractProcessOperation(InformationProcessOperationMessage msg)
    {
        if (string.IsNullOrEmpty(msg.id))
            this.Id = ProcessOperationManager.GenerateOperationId();
        else
            this.Id = msg.id;

        this.name = msg.name;

        ProcessOperationManager.RegisterOperation(this);

        ulong id;
        ulong.TryParse(msg.opEventId, out id);

        this.OperationEvent = ProcessOperationEvent.GetOrCreateOperationEvent(this, id);
    }

    public void SetName(string name)
    {
        this.name = name;

        OnOperationUpdated?.Invoke(this);
    }

    /// <summary>
    /// Clears the operation. Must be called when an operation is deleted to unregister the operation.
    /// </summary>
    public virtual void Clear()
    {
        ProcessOperationManager.UnRegisterOperation(this.Id);
        IInternalEventController eventController = EventModuleController.Controller as IInternalEventController;
        eventController.DeleteEvent(this.OperationEvent.Id.Value);
    }

    /// <summary>
    /// Must be call when an operation is done.
    /// </summary>
    protected void NotifyOperationDone(ulong userId)
    {
        OnOperationDone?.Invoke(this, userId);

        this.OperationEvent.Called(GetOutput());
    }

    /// <summary>
    /// Returns a message which describes this operation.
    /// </summary>
    /// <returns></returns>
    public abstract InformationProcessOperationMessage GetInformation();

    /// <summary>
    /// Sets <see cref="InformationProcessOperationMessage"/> fields which are common to all <see cref="AbstractProcessOperation"/>.
    /// </summary>
    /// <param name="msg"></param>
    protected virtual void SetInformationMessage(InformationProcessOperationMessage msg)
    {
        msg.id = this.Id;
        msg.name = this.name;
        msg.opEventId = this.OperationEvent.Id.ToString();
    }

    /// <summary>
    /// Updates all data (except id).
    /// </summary>
    /// <param name="message"></param>
    public virtual void UpdateData(InformationProcessOperationMessage message)
    {
        if (this.Id != message.id)
        {
            UnityEngine.Debug.LogError("This message is not for this operation. Ids are different : " + this.Id + " != " + message.id);
        }

        if (this.name != message.name)
        {
            this.name = ProcessOperationManager.GetUniqueOperationName(message.name);
        }

        IInternalEventController eventController = EventModuleController.Controller as IInternalEventController;
        eventController.ForceSetEventName(this.OperationEvent, this.name);

        UpdateSpecificData(message);
        OnOperationUpdated?.Invoke(this);
    }

    /// <summary>
    /// Updates specific data from a message.
    /// </summary>
    /// <param name="message"></param>
    protected abstract void UpdateSpecificData(InformationProcessOperationMessage message);

    public virtual List<object> GetOutput() => new();

    /// <summary>
    /// Returns umi3D operations to display a user helper for this process operation. 
    /// </summary>
    /// <returns></returns>
    public abstract List<Operation> DisplayHelper();

    /// <summary>
    /// Returns umi3d operations to hide a user helper displayed by <see cref="DisplayHelper"/>.
    /// </summary>
    /// <returns></returns>
    public abstract List<Operation> HideHelper();

    #endregion
}

#region Message

/// <summary>
/// If this message is "empty" (= id is null or empty), this message is used to create a new operation.
/// </summary>
public class InformationProcessOperationMessage : AbstractComponentMessage
{
    public string id = string.Empty;

    public string name = string.Empty;

    public string opEventId = "0";
}

#endregion