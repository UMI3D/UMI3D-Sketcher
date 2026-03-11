using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Dreamtime.Pose;
using inetum.unityUtils;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;

/// <summary>
/// Component that display a pose gizmo and other useful information on the sketcher.
/// </summary>
[AssetPath("Components/User Pose")]
[ComponentLabel("Skeleton Visualizer")]
public class ComponentSkeletonVisualizer : AbstractComponent, IMultiEditable
{
    #region Fields

    private PoseAnimation poseAnimation;
    private bool displayDefaultAvatar;

    private bool IsNodeAnchored;
    private int anchoringNodeId = -1;
    private int anchoringNodeProductId = -1;
    private string anchoringNodePartName = string.Empty;
    private int anchoringNodeFrontId = -1;

    private bool UseBindingCalculator;
    private int bindingNodeId = -1;
    private int bindingNodeProductId = -1;
    private string bindingNodePartName = string.Empty;
    private int bindingNodeFrontId = -1;
    private uint bindingBone = BoneType.Hips;

    #endregion Fields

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

    private AbstractAsset asset;

    /// <summary>
    /// Sets Up the ComponentPoseSelector and the game object it is on with all the components needed in their required state
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);
        this.poseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();

        this.asset = collection as AbstractAsset;

        PlayAPI.onAssetPositionModified.AddListener(ForceUpdateUI);
        PlayAPI.onAssetRotationModified.AddListener(ForceUpdateUI);
    }

    private void ForceUpdateUI(int assetId, Vector3Dto _)
    {
        if (this.collection is not AbstractAsset asset || assetId != asset.id)
            return;

        PlayAPI.OnComponentModified(this);
    }

    #endregion Lifecycle

    #region Messaging

    /// <summary>
    /// Get all the need information about the state of the HandposeAnimator
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        this.poseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();

        List<string> poseNames = new();
        IntraversePoseRegister.Instance.PoseAnimations.ForEach(p =>
        {
            poseNames.Add(p.Name);
        });

        var information = new SkeletonVisualizerComponentMessage.InformationMessage
        {
            AssetId = this.asset.id,

            PoseAssetName = this.poseAnimation.Name,
            DisplayDefaultAvatar = this.displayDefaultAvatar,

            IsAnchored = this.IsNodeAnchored,
            anchoringAssetId = this.anchoringNodeId,
            anchoringAssetProductId = this.anchoringNodeProductId,
            anchoringAsset = this.anchoringNodePartName,
            anchoringAssetFrontId = this.anchoringNodeFrontId,

            UseBindingCalculator = this.UseBindingCalculator,
            bindingBoneName = BoneTypeHelper.GetBoneName(this.bindingBone),
            bindingAssetId = this.bindingNodeId,
            bindingAssetProductId = this.bindingNodeProductId,
            bindingAssetName = this.bindingNodePartName,
            bindingAssetFrontId = this.bindingNodeFrontId,
        };

        return information;
    }

    /// <summary>
    /// Receive a message from the COmponentHandPOseAnimatorEditor
    /// </summary>
    /// <param name="message"></param>
    public override void ReceiveMessage(AbstractComponentMessage componentMessage)
    {
        if (componentMessage is SkeletonVisualizerComponentMessage poseSelectorMessage)
        {
            switch (poseSelectorMessage)
            {
                case SkeletonVisualizerComponentMessage.InformationMessage message:
                    {
                        SetPose(message.PoseAssetName);
                        SetDisplayDefaultAvatar(message.DisplayDefaultAvatar);

                        SetIsAnchored(message.IsAnchored);
                        SetAnchoringNodeAsset(message.anchoringAssetId, message.anchoringAssetProductId, message.anchoringAsset, message.anchoringAssetFrontId);

                        SetUseBindingCalculator(message.UseBindingCalculator);
                        SetBoundAssetId(message.bindingAssetId, message.bindingAssetProductId, message.bindingAssetName, message.bindingAssetFrontId);
                        SetBindingBoneName(message.bindingBoneName);

                        break;
                    }

                case SkeletonVisualizerComponentMessage.SetPoseAssetMessage message:
                    {
                        SetPose(message.PoseAssetName);
                        break;
                    }

                case SkeletonVisualizerComponentMessage.SetDisplayDefaultAvatarMessage message:
                    {
                        SetDisplayDefaultAvatar(message.DisplayDefaultAvatar);
                        break;
                    }

                case SkeletonVisualizerComponentMessage.SetPoseIsAnchoredMessage message:
                    {
                        SetIsAnchored(message.IsAnchored);
                        break;
                    }

                case SkeletonVisualizerComponentMessage.SetPoseAnchoringNodeReferenceMessage message:
                    {
                        SetAnchoringNodeAsset(message.anchoringAssetId, message.anchoringAssetProductId, message.anchoringAsset, message.anchoringAssetFrontId);
                        break;
                    }

                case SkeletonVisualizerComponentMessage.SetUseBindingCalculatorMessage message:
                    {
                        SetUseBindingCalculator(message.UseBindingCalculator);
                        break;
                    }

                case SkeletonVisualizerComponentMessage.SetBoundNodeReferenceMessage message:
                    {
                        SetBoundAssetId(message.bindingAssetId, message.bindingAssetProductId, message.bindingAssetName, message.bindingAssetFrontId);
                        break;
                    }

                case SkeletonVisualizerComponentMessage.SetBindingBoneMessage message:
                    {
                        SetBindingBoneName(message.bindingBoneName);
                        break;
                    }

                default:
                    DigitalTwinMaker.Console.Log(new MessageUnknownForComponent(componentMessage, this), false);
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

        SetValueAndNotifyIfChanged(ref this.poseAnimation, newPoseAnimation);
    }

    private void SetDisplayDefaultAvatar(bool displayDefaultAvatar)
    {
        SetValueAndNotifyIfChanged(ref this.displayDefaultAvatar, displayDefaultAvatar);
    }

    private void SetIsAnchored(bool isAnchored)
    {
        SetValueAndNotifyIfChanged(ref this.IsNodeAnchored, isAnchored);
    }

    private void SetAnchoringNodeAsset(int assetId, int productId, string partName, int frontId)
    {
        SetValueAndNotifyIfChanged(ref this.anchoringNodeId, assetId);
        SetValueAndNotifyIfChanged(ref this.anchoringNodeProductId, productId);
        SetValueAndNotifyIfChanged(ref this.anchoringNodePartName, partName);
        SetValueAndNotifyIfChanged(ref this.anchoringNodeFrontId, frontId);
    }

    private void SetUseBindingCalculator(bool useBindingCalculator)
    {
        SetValueAndNotifyIfChanged(ref this.UseBindingCalculator, useBindingCalculator);
    }

    private void SetBindingBoneName(string bindingBoneName)
    {
        uint boneType = BoneTypeHelper.GetBoneNames().FirstOrDefault(x => x.Value == bindingBoneName).Key;
        SetValueAndNotifyIfChanged(ref this.bindingBone, boneType);
    }

    private void SetBoundAssetId(int assetId, int productId, string partName, int frontId)
    {
        SetValueAndNotifyIfChanged(ref this.bindingNodeId, assetId);
        SetValueAndNotifyIfChanged(ref this.bindingNodeProductId, productId);
        SetValueAndNotifyIfChanged(ref this.bindingNodePartName, partName);
        SetValueAndNotifyIfChanged(ref this.bindingNodeFrontId, frontId);
    }

    #endregion Messaging
}