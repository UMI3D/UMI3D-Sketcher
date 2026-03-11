using DigitalTwinMaker.Scene;
using Dreamtime;
using Dreamtime.Pose;
using dtm.process.manager;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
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

        poseSubcomponent = new PoseSubcomponent(this, "0");
        poseSubcomponent.Setup();

        isPoseActiveCondition = new UMI3DEnvironmentPoseCondition();
        poseSubcomponent.PoseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST);
        poseSubcomponent.PoseAnimator.ActivationConditions.Add(isPoseActiveCondition);

        processEventStartObserver = new(StartPose, () => PlayAPI.OnComponentModified(this));
        processEventEndObserver = new(StopPose, () => PlayAPI.OnComponentModified(this));

        processOperationStartObserver = new(StartPose, () => PlayAPI.OnComponentModified(this));
        processOperationEndObserver = new(StopPose, () => PlayAPI.OnComponentModified(this));
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);
        poseSubcomponent.OnClear();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    public override void OnValueChange()
    {
        // ?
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
            isPoseActiveCondition.Validate(closestUser),
            new CheckPoseAnimatorConditionsRequest(poseSubcomponent.PoseAnimator.Id()) { users = new() { closestUser }, ShouldActivate = true }
        });
    }

    private void StopPose()
    {
        UMI3DUser closestUser = GetClosestUser();

        if (closestUser == null)
            return;

        TransactionHelper.DispatchAsTransaction(new Operation[]
        {
            isPoseActiveCondition.Invalidate(closestUser),
            new CheckPoseAnimatorConditionsRequest(poseSubcomponent.PoseAnimator.Id()) { users = new() { closestUser }, ShouldActivate = false }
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
                                                                                     .Select(u => (user: u, distance: ((u.CurrentTrackingFrame?.position.Struct() ?? (UnityEngine.Vector3.one * float.MaxValue)) - poseSubcomponent.PoseAnimator.transform.position).magnitude))
                                                                                     .ToList();


        float minDistance = float.MaxValue;
        UMI3DUser closestUser = null;
        foreach (var user in usersByDistance)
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
            pose = (PoseSubcomponentMessage.InformationMessage)poseSubcomponent.GetInformation(),
            eventStartId = processEventStartObserver.observableId,
            eventEndId = processEventEndObserver.observableId,
            operationStartId = processOperationStartObserver.observableId,
            operationEndId = processOperationEndObserver.observableId,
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
                        poseSubcomponent.ReceiveMessage(message.pose);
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
            poseSubcomponent.ReceiveMessage(subcomponentMessage);
        }
    }

    #region Setters

    private void SetEventStart(string eventStartId)
    {
        if (eventStartId == string.Empty)
            return;

        processEventStartObserver.SetEvent(eventStartId, true);
    }

    private void SetEventEnd(string eventEndId)
    {
        if (eventEndId == string.Empty)
            return;

        processEventEndObserver.SetEvent(eventEndId, true);
    }

    private void SetOperationStart(string operationStartId)
    {
        if (operationStartId == string.Empty)
            return;

        processOperationStartObserver.SetOperation(operationStartId, true);
    }

    private void SetOperationEnd(string operationEndId)
    {
        if (operationEndId == string.Empty)
            return;

        processOperationEndObserver.SetOperation(operationEndId, true);
    }

    #endregion Setters

    #endregion Messaging
}