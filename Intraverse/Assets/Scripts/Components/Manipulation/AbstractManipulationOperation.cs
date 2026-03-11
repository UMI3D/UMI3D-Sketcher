using DigitalTwinMaker.Scene;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;
using static umi3d.edk.interaction.AbstractInteraction;

/// <summary>
/// This class is the base for all manipulation that can be done for each AbstractManipualtionComponent.
/// </summary>
public abstract class AbstractManipulationOperation : AbstractProcessOperation
{
    #region Fields

    /// <summary>
    /// Name used on clients for theses manipulations.
    /// </summary>
    public string displayName = string.Empty;

    /// <summary>
    /// This operation can only be done if this list of tests is true.
    /// </summary>
    public List<IOTTest> couldBeDoneIf = new();

    /// <summary>
    /// This operation can not be done if one of these tests is false.
    /// </summary>
    public List<IOTTest> couldNotBeDoneIf = new();

    /// <summary>
    /// Is equal to true :
    /// - if a user is interacting with the associated AbstractManipulationComponent 
    /// - if all couldBeDoneIf and couldNotBeDoneIf tests were ok.
    /// - if start conditions were ok.
    /// Return to false if the operation is triggered.
    /// </summary>
    protected bool canBeDone = false;

    /// <summary>
    /// Manipulation linked with this operation.
    /// </summary>
    public AbstractManipulationComponent manipulation;

    /// <summary>
    /// The operation is detected after validationTime seconds (only relevant if the manipulation is performed by a user without hand tracking.
    /// </summary>
    public float validationTime;

    /// <summary>
    /// Pick event for this operation.
    /// </summary>
    public UMI3DEvent pickEvent;

    /// <summary>
    /// Defines if the initial values must be inside or without the ranges defined.
    /// </summary>
    public OperationRangeConditionType initialConditionType = OperationRangeConditionType.Inside;

    /// <summary>
    /// Defines if the destination values must be inside or without the ranges defined.
    /// </summary>
    public OperationRangeConditionType destinationConditionType = OperationRangeConditionType.Inside;

    private ManipulationInteractionData interactionData;

    #endregion

    #region Methods

    /// <summary>
    /// Constructor from a message.
    /// </summary>
    /// <param name="msg"></param>
    public AbstractManipulationOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg)
    {
        this.manipulation = manipulation;
        this.displayName = msg.displayName;
        this.validationTime = msg.validationTime;
        this.initialConditionType = msg.initialConditionType;
        this.destinationConditionType = msg.destinationConditionType;

        foreach (InformationIotTestMessage iotMsg in msg.couldBeDoneIf)
        {
            var test = IOTTest.CreateTestFromMessage(iotMsg);
            if (test != null)
            {
                test.OnTestFailed += OnTestFailed;
                this.couldBeDoneIf.Add(test);
            }
        }

        foreach (InformationIotTestMessage iotMsg in msg.couldNotBeDoneIf)
        {
            var test = IOTTest.CreateTestFromMessage(iotMsg);
            if (test != null)
            {
                test.OnTestFailed += OnTestFailed;
                this.couldNotBeDoneIf.Add(test);
            }
        }
    }

    /// <summary>
    /// When associated AbstractManipulationComponent starts being used, check if its is allowed.
    /// </summary>
    public void OnManipulationStart()
    {
        this.timeSpentInCanBeDoneZone = 0.0f;

        ProcessOperationManager.OnOperationBegin();

        bool ok = true;
        foreach (IOTTest t in this.couldBeDoneIf)
        {
            if (!t.PerformTest(true))
            {
                ok = false;
            }
        }

        foreach (IOTTest t in this.couldNotBeDoneIf)
        {
            if (t.PerformTest(false))
            {
                ok = false;
            }
        }

        if (!CheckStartState())
        {
            ok = false;
        }

        ProcessOperationManager.OnOperationEnd(this, ok);

        if (ok)
            this.canBeDone = true;
    }

    /// <summary>
    /// Checks if the initial state allows this operation to be possibily triggered in the future.
    /// </summary>
    /// <param name="manipulation"></param>
    /// <returns></returns>
    public abstract bool CheckStartState();

    /// <summary>
    /// Pick callback for UMI3DEvent created fo rthis operation (only for browser with no hand tracked).
    /// </summary>
    /// <param name="interaction"></param>
    public virtual void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        this.interactionData = new(interaction);
    }

    public override List<object> GetOutput()
    {
        List<object> l = base.GetOutput();

        if (this.interactionData != null)
        {
            l.Add(this.interactionData.user);
            l.Add(this.interactionData.boneType);
            l.Add(this.interactionData.bonePosition);
            l.Add(this.interactionData.boneRotation);
        }

        return l;
    }

    public void OnManipulationEnd()
    {
        this.canBeDone = false;
    }

    private float timeSpentInCanBeDoneZone = 0.0f;

    /// <summary>
    /// If the operation can be done, checks if the validation condition is completed. 
    /// </summary>
    /// <param name="deltaTime"></param>
    /// <param name="needToCheckValidationTime">For users with hand tracking, a detection time should be used</param>
    /// <param name="restartOperationDetection">To allow to du multiple operations with the same movement.</param>
    public void OnManipulationChanged(float deltaTime, bool needToCheckValidationTime, bool restartOperationDetection, ManipulationInteractionData interactionData)
    {
        this.interactionData = interactionData;

        if (this.canBeDone)
        {
            if (!needToCheckValidationTime)
            {
                if (CheckIfValidationCondition(this.manipulation))
                {
                    NotifyOperationDone(restartOperationDetection, interactionData.user.Id());
                }
            }
            else
            {
                if (CheckIfValidationCondition(this.manipulation))
                {
                    if (this.timeSpentInCanBeDoneZone >= this.validationTime)
                    {
                        NotifyOperationDone(restartOperationDetection, interactionData.user.Id());
                    }
                    else
                        this.timeSpentInCanBeDoneZone += deltaTime;
                }
                else
                {
                    this.timeSpentInCanBeDoneZone = 0;
                }
            }
        }
    }

    /// <summary>
    /// Checks if this operation can be triggered (required if needValidationTimeToBeTriggered = false);
    /// </summary>
    public abstract bool CheckIfValidationCondition(AbstractManipulationComponent manipulation);

    /// <summary>
    /// Must be call when an operation is done.
    /// </summary>
    /// <param name="restartOperationDetection">To allow to du multiple operations with the same movement.</param>
    protected void NotifyOperationDone(bool restartOperationDetection, ulong userId)
    {
        base.NotifyOperationDone(userId);
        OnManipulationEnd();

        if (restartOperationDetection)
            this.manipulation.OnManipulationStart(this.manipulation.user);
    }

    /// <summary>
    /// Sets InformationManipulationOperationMessage fields which are common to all AbstractManipulationOperation.
    /// </summary>
    /// <param name="msg"></param>
    protected virtual void SetInformationMessage(InformationManipulationOperationMessage msg)
    {
        base.SetInformationMessage(msg);

        msg.displayName = this.displayName;
        msg.validationTime = this.validationTime;
        msg.initialConditionType = this.initialConditionType;
        msg.destinationConditionType = this.destinationConditionType;

        msg.couldBeDoneIf = new List<InformationIotTestMessage>();
        foreach (IOTTest t in this.couldBeDoneIf)
            msg.couldBeDoneIf.Add(t.GetInformation());

        msg.couldNotBeDoneIf = new List<InformationIotTestMessage>();
        foreach (IOTTest t in this.couldNotBeDoneIf)
            msg.couldNotBeDoneIf.Add(t.GetInformation());
    }

    /// <summary>
    /// Updates all data (except id).
    /// </summary>
    /// <param name="message"></param>
    public override void UpdateData(InformationProcessOperationMessage msg)
    {
        base.UpdateData(msg);

        if (msg is InformationManipulationOperationMessage message)
        {
            this.displayName = message.displayName;

            this.validationTime = message.validationTime;
            this.initialConditionType = message.initialConditionType;
            this.destinationConditionType = message.destinationConditionType;

            foreach (IOTTest test in this.couldBeDoneIf)
            {
                test.OnTestFailed -= OnTestFailed;
            }

            this.couldBeDoneIf.Clear();

            foreach (InformationIotTestMessage m in message.couldBeDoneIf)
            {
                var test = IOTTest.CreateTestFromMessage(m);
                test.OnTestFailed += OnTestFailed;
                this.couldBeDoneIf.Add(test);
            }

            foreach (IOTTest test in this.couldNotBeDoneIf)
            {
                test.OnTestFailed -= OnTestFailed;
            }

            this.couldNotBeDoneIf.Clear();
            foreach (InformationIotTestMessage m in message.couldNotBeDoneIf)
            {
                var test = IOTTest.CreateTestFromMessage(m);
                test.OnTestFailed += OnTestFailed;
                this.couldNotBeDoneIf.Add(test);
            }

            if (this.pickEvent != null)
            {
                this.pickEvent.Display.name = string.IsNullOrEmpty(this.displayName) ? this.name : this.displayName;
            }
        }
    }

    /// <summary>
    /// When a thing is removed, updates all tests.
    /// </summary>
    /// <param name="thing"></param>
    public void OnThingRemoved(GenericThing thing)
    {
        foreach (IOTTest c in this.couldBeDoneIf)
            c.OnThingRemoved(thing);
        foreach (IOTTest c in this.couldNotBeDoneIf)
            c.OnThingRemoved(thing);
    }

    private void OnTestFailed(ErrorLevel level, string testName, string message)
    {
        ProcessOperationManager.NotifyError(this.Id, new OperationError
        {
            operationName = this.name,
            errorLevel = level,
            testName = testName,
            errorMessage = message
        }); ;
    }

    #region AbstractProcessOperation

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> DisplayHelper()
    {
        return this.manipulation.DisplayHelper(true);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> HideHelper()
    {
        return this.manipulation.DisplayHelper(false);
    }

    #endregion

    #endregion

    public class ManipulationInteractionData
    {
        public UMI3DUser user;

        public Vector3 bonePosition;

        public Quaternion boneRotation;

        public uint boneType;

        public ManipulationInteractionData(UMI3DUser user, Vector3 bonePosition, Quaternion boneRotation, uint boneType)
        {
            this.user = user;
            this.bonePosition = bonePosition;
            this.boneRotation = boneRotation;
            this.boneType = boneType;
        }

        public ManipulationInteractionData(InteractionEventContent interaction)
        {
            this.user = interaction.user;
            this.bonePosition = interaction.bonePosition.Struct();
            this.boneRotation = interaction.boneRotation.Quaternion();
            this.boneType = interaction.boneType;
        }
    }
}

#region Message

/// <summary>
/// If this message is "empty" (= id is null or empty), this message is used to create a new operation.
/// </summary>
public class InformationManipulationOperationMessage : InformationProcessOperationMessage
{
    public string displayName;

    public OperationRangeConditionType initialConditionType = OperationRangeConditionType.Inside;
    public OperationRangeConditionType destinationConditionType = OperationRangeConditionType.Inside;

    public float validationTime;

    public List<InformationIotTestMessage> couldBeDoneIf = new();
    public List<InformationIotTestMessage> couldNotBeDoneIf = new();
}

#endregion

#region Exception 

public class ImpossibleToCreateManipulationOperatioFromMessageException : Exception
{
    public ImpossibleToCreateManipulationOperatioFromMessageException(string msg) : base(msg)
    {

    }
}

#endregion

public enum OperationRangeConditionType
{
    Inside,
    Outside
}
