using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Dreamtime.Pose;
using inetum.unityUtils;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.pose;
using UnityEngine;

[AssetPath("Components/User Pose")]
[ComponentLabel("Set Skeleton Pose (Legacy)")]
public class ComponentPoseSelector : AbstractComponent, IMultiEditable
{
    #region Fields

    private UMI3DPoseAnimator poseAnimator;
    private AbstractSkeletonPoseAnimatorComponentModeHandler componentModeHandler;
    private SkeletonPoseAnimatorComponentMode componentMode = SkeletonPoseAnimatorComponentMode.DEFAULT;
    private UMI3DNode node;
    private UMI3DInteractable interactable;
    private PoseAnimation poseAnimation;
    private float poseAnimatorActivationDistance = 1f;
    private bool poseAnimatorIgnoreHeightInDistance = false;
    public float poseOverridingDuration = 0f;

    #endregion Fields

    #region Dependencies

    private IPoseManager umi3dPoseManagerService;

    #endregion Dependencies

    #region Component

    /// <summary>
    /// Ask for an instance of the ComponentHandPoseAnimator
    /// </summary>
    /// <returns>Returns a new ComponentHandPoseAnimator</returns>
    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentPoseSelector();
    }

    /// <summary>
    /// Ask for the list of dependencies of the ComponantHandPoseAnimator
    /// </summary>
    /// <returns>Returns a list of dependencies</returns>
    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    /// <summary>
    /// Check if the component is compatible with an other components
    /// </summary>
    /// <param name="otherComponent"></param>
    /// <returns></returns>
    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    #endregion Component

    #region Lifecycle

    public override void OnValueChange()
    {
        // ?
    }

    /// <summary>
    /// When this instance of the component is destroyed
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="notifyPlayAPI"></param>
    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        ((AbstractAsset)collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
        UnityEngine.Object.Destroy(poseAnimator);
    }

    /// <summary>
    /// Sets Up the ComponentPoseSelector and the game object it is on with all the components needed in their required state
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        AbstractAsset asset = collection as AbstractAsset;
        GameObject gameObject = asset.gameObject;

        node = gameObject.GetComponent<UMI3DNode>();

        poseAnimator = gameObject.AddComponent<UMI3DPoseAnimator>();
        poseAnimator.RelativeNode = node;

        poseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        poseAnimator.Pose = poseAnimation.poseResource;
        poseAnimator.PoseClip.SetValue(poseAnimation.poseClip);

        poseAnimator.Id(); // register

        asset.DeclareInteraction(this, true, out _);
        interactable = gameObject.GetComponent<UMI3DInteractable>();

        ApplyPoseConditionMode(componentMode);
        componentModeHandler.Duration = poseOverridingDuration;
        componentModeHandler.ActivationDistance = poseAnimatorActivationDistance;
        componentModeHandler.IgnoreHeightInDistance = poseAnimatorIgnoreHeightInDistance;
    }

    #endregion Lifecycle

    private void ApplyPoseConditionMode(SkeletonPoseAnimatorComponentMode poseConditionMode)
    {
        componentModeHandler = poseConditionMode switch
        {
            SkeletonPoseAnimatorComponentMode.HOVER => new HoverSkeletonPoseAnimatorComponentModeHandler(poseAnimator, interactable),
            SkeletonPoseAnimatorComponentMode.TRIGGER => new TriggerSkeletonPoseAnimatorComponentModeHandler(poseAnimator, interactable),
            SkeletonPoseAnimatorComponentMode.HOLD => new HoldSkeletonPoseAnimatorComponentModeHandler(poseAnimator, interactable),
            _ => new DistanceOnlySkeletonPoseAnimatorComponentModeHandler(poseAnimator),
        };

        SetPoseDuration(poseOverridingDuration);
        SetActivationDistance(poseAnimatorActivationDistance);
        SetIgnoreHeightInDistance(poseAnimatorIgnoreHeightInDistance);

        componentModeHandler.Set();
    }

    #region Messaging

    /// <summary>
    /// Get all the need information about the state of the HandposeAnimator
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        poseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();

        List<string> poseNames = new List<string>();
        IntraversePoseRegister.Instance.PoseAnimations.ForEach(p =>
        {
            poseNames.Add(p.Name);
        });

        var information = new SkeletonPoseAnimatorComponentMessage.InformationMessage
        {
            PoseName = poseAnimation.Name,
            ActivationDistance = poseAnimatorActivationDistance,
            IgnoreHeightInDistance = poseAnimatorIgnoreHeightInDistance,
            PoseDuration = poseOverridingDuration,
            PoseConditionsMode = componentMode
        };

        return information;
    }

    /// <summary>
    /// Receive a message from the COmponentHandPOseAnimatorEditor
    /// </summary>
    /// <param name="message"></param>
    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is SkeletonPoseAnimatorComponentMessage poseSelectorMessage)
        {
            switch (poseSelectorMessage)
            {
                case SkeletonPoseAnimatorComponentMessage.SetPoseMessage selectedPoseMessage:
                    {
                        SetPose(selectedPoseMessage.PoseName);
                        break;
                    }

                case SkeletonPoseAnimatorComponentMessage.SetPoseConditionModeMessage activationModeMessage:
                    {
                        SetPoseConditionMode(activationModeMessage.PoseConditionsMode);
                        break;
                    }

                case SkeletonPoseAnimatorComponentMessage.SetPoseActivationDistanceMessage activationDistanceMessage:
                    {
                        SetActivationDistance(activationDistanceMessage.ActivationDistance);
                        break;
                    }

                case SkeletonPoseAnimatorComponentMessage.SetIgnoreHeightInDistanceMessage ignoreHeightInDistanceMessage:
                    {
                        SetIgnoreHeightInDistance(ignoreHeightInDistanceMessage.IgnoreHeightInDistance);
                        break;
                    }

                case SkeletonPoseAnimatorComponentMessage.SetPoseDurationMessage poseDurationMessage:
                    {
                        SetPoseDuration(poseDurationMessage.PoseDuration);
                        break;
                    }

                case SkeletonPoseAnimatorComponentMessage.InformationMessage informationPoseSelectorMessage:
                    {
                        SetPose(informationPoseSelectorMessage.PoseName);
                        SetActivationDistance(informationPoseSelectorMessage.ActivationDistance);
                        SetIgnoreHeightInDistance(informationPoseSelectorMessage.IgnoreHeightInDistance);
                        SetPoseDuration(informationPoseSelectorMessage.PoseDuration);
                        SetPoseConditionMode(informationPoseSelectorMessage.PoseConditionsMode);

                        break;
                    }

                default:
                    DigitalTwinMaker.Console.Log(new MessageUnknownForComponent(message, this), false);
                    break;
            }
        }
    }

    private void SetPose(string poseName)
    {
        PoseAnimation newPoseAnimation = IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault(p => p.Name == poseName);

        if (newPoseAnimation == null)
        {
            string message = "Pose not found. Reset to default pose instead.";
            DigitalTwinMaker.Console.Log(message, LOG_SEVERITY.Medium);
            UnityEngine.Debug.LogWarning(message);
            newPoseAnimation = IntraversePoseRegister.Instance.PoseAnimations.First();
        }

        poseAnimation = newPoseAnimation;
        poseAnimator.Pose = newPoseAnimation.poseResource;
        poseAnimator.PoseClip.SetValue(poseAnimation.poseClip);

        SetValueAndNotifyIfChanged(ref this.poseAnimation, newPoseAnimation);
    }

    private void SetPoseConditionMode(SkeletonPoseAnimatorComponentMode poseConditionMode)
    {
        componentModeHandler?.Reset();
        ApplyPoseConditionMode(poseConditionMode);

        SetValueAndNotifyIfChanged(ref this.componentMode, poseConditionMode);
    }

    private void SetActivationDistance(float activationDistance)
    {
        componentModeHandler.ActivationDistance = activationDistance;

        SetValueAndNotifyIfChanged(ref this.poseAnimatorActivationDistance, activationDistance);
    }

    private void SetIgnoreHeightInDistance(bool ignoreHeightInDistance)
    {
        componentModeHandler.IgnoreHeightInDistance = ignoreHeightInDistance;

        SetValueAndNotifyIfChanged(ref this.poseAnimatorIgnoreHeightInDistance, ignoreHeightInDistance);
    }

    private void SetPoseDuration(float poseDuration)
    {
        if (poseDuration < 0)
            poseDuration = 0;

        componentModeHandler.Duration = poseDuration;

        SetValueAndNotifyIfChanged(ref this.poseOverridingDuration, poseDuration);
    }

    #endregion Messaging
}