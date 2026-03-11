using DigitalTwinMaker.Scene;
using Dreamtime;
using Dreamtime.Pose;
using dtm.process.manager;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.userCapture.pose;

/// <summary>
/// Component that activate poses for users based on an event or an operation.
/// </summary>
/// Message : <see cref="ComponentSkeletonPoseOnEventMessage"/>
/// Inspector : <see cref="DigitalTwinMaker.ComponentInspector.ComponentSkeletonPoseOnEventInspector"/>
[AssetPath("Components/User Pose")]
[ComponentLabel("Set Pose on Event")]
public class ComponentSkeletonPoseOnEvent : AbstractComponent, IMultiEditable
{
    private ProcessEventObserver processEventStartObserver;
    private ProcessEventObserver processEventEndObserver;
    private ProcessOperationObserver processOperationStartObserver;
    private ProcessOperationObserver processOperationEndObserver;

    /// <summary>
    /// Operation validated when pose is started.
    /// </summary>
    private UMI3DEnvironmentPoseCondition isPoseActiveCondition;

    private PoseSubcomponent poseSubcomponent;

    #region Lifecycle

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        this.poseSubcomponent = new PoseSubcomponent(this, "0");
        this.poseSubcomponent.Setup();

        this.isPoseActiveCondition = new UMI3DEnvironmentPoseCondition();
        this.poseSubcomponent.PoseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST);
        this.poseSubcomponent.PoseAnimator.ActivationConditions.Add(this.isPoseActiveCondition);

        this.processEventStartObserver = new(StartPose, () => PlayAPI.OnComponentModified(this));
        this.processEventEndObserver = new(StopPose, () => PlayAPI.OnComponentModified(this));

        this.processOperationStartObserver = new(StartPose, () => PlayAPI.OnComponentModified(this));
        this.processOperationEndObserver = new(StopPose, () => PlayAPI.OnComponentModified(this));
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);
        this.poseSubcomponent.OnClear();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentSkeletonPoseOnEvent();
    }

    #endregion Lifecycle

    #region Logic

    private void StartPose()
    {
        UMI3DUser closestUser = GetClosestUser();

        if (closestUser == null)
            return;

        TransactionHelper.DispatchAsTransaction(new Operation[]
        {
            this.isPoseActiveCondition.Validate(closestUser),
            new CheckPoseAnimatorConditionsRequest(this.poseSubcomponent.PoseAnimator.Id()) { users = new() { closestUser }, ShouldActivate = true }
        });
    }

    private void StopPose()
    {
        UMI3DUser closestUser = GetClosestUser();

        if (closestUser == null)
            return;

        TransactionHelper.DispatchAsTransaction(new Operation[]
        {
            this.isPoseActiveCondition.Invalidate(closestUser),
            new CheckPoseAnimatorConditionsRequest(this.poseSubcomponent.PoseAnimator.Id()) { users = new() { closestUser }, ShouldActivate = false }
        });
    }

    /// <summary>
    /// Get the closest user to the current node
    /// </summary>
    /// <returns></returns>
    private UMI3DUser GetClosestUser()
    {
        IEnumerable<(UMI3DCollaborationUser user, float distance)> usersByDistance = UMI3DServer.Instance.Users()
                                                                                     .Cast<UMI3DCollaborationUser>()
                                                                                     .Select(u => (user: u, distance: ((u.CurrentTrackingFrame?.position.Struct() ?? (UnityEngine.Vector3.one * float.MaxValue)) - this.poseSubcomponent.PoseAnimator.transform.position).magnitude))
                                                                                     .ToList();

        float minDistance = float.MaxValue;
        UMI3DUser closestUser = null;
        foreach ((UMI3DCollaborationUser user, float distance) user in usersByDistance)
        {
            if (user.distance < minDistance)
            {
                minDistance = user.distance;
                closestUser = user.user;
            }
        }

        return closestUser;
    }

    #endregion Logic

    #region Messaging

    public override AbstractComponentMessage GetInformation()
    {
        return new ComponentSkeletonPoseOnEventMessage.InformationMessage()
        {
            pose = (PoseSubcomponentMessage.InformationMessage)this.poseSubcomponent.GetInformation(),
            eventStartId = this.processEventStartObserver.observableId,
            eventEndId = this.processEventEndObserver.observableId,
            operationStartId = this.processOperationStartObserver.observableId,
            operationEndId = this.processOperationEndObserver.observableId,
        };
    }

    public override void ReceiveMessage(AbstractComponentMessage componentMessage)
    {
        if (componentMessage is ComponentSkeletonPoseOnEventMessage componentSkeletonPoseOnEventMessage)
        {
            switch (componentSkeletonPoseOnEventMessage)
            {
                case ComponentSkeletonPoseOnEventMessage.InformationMessage message:
                    {
                        this.poseSubcomponent.ReceiveMessage(message.pose);
                        SetEventStart(message.eventStartId);
                        SetEventEnd(message.eventEndId);
                        SetOperationStart(message.operationStartId);
                        SetOperationEnd(message.operationEndId);
                        return;
                    }

                case ComponentSkeletonPoseOnEventMessage.EventStartMessage message:
                    SetEventStart(message.eventId);
                    return;

                case ComponentSkeletonPoseOnEventMessage.EventEndMessage message:
                    SetEventEnd(message.eventId);
                    return;

                case ComponentSkeletonPoseOnEventMessage.OperationStartMessage message:
                    SetOperationStart(message.operationId);
                    return;

                case ComponentSkeletonPoseOnEventMessage.OperationEndMessage message:
                    SetOperationEnd(message.operationId);
                    return;

                default:
                    return;
            }
        }
        else if (componentMessage is PoseSubcomponentMessage subcomponentMessage)
        {
            this.poseSubcomponent.ReceiveMessage(subcomponentMessage);
        }
    }

    #region Setters

    private void SetEventStart(string eventStartId)
    {
        if (eventStartId == string.Empty)
            return;

        this.processEventStartObserver.SetEvent(eventStartId, true);
    }

    private void SetEventEnd(string eventEndId)
    {
        if (eventEndId == string.Empty)
            return;

        this.processEventEndObserver.SetEvent(eventEndId, true);
    }

    private void SetOperationStart(string operationStartId)
    {
        if (operationStartId == string.Empty)
            return;

        this.processOperationStartObserver.SetOperation(operationStartId, true);
    }

    private void SetOperationEnd(string operationEndId)
    {
        if (operationEndId == string.Empty)
            return;

        this.processOperationEndObserver.SetOperation(operationEndId, true);
    }

    #endregion Setters

    #endregion Messaging
}