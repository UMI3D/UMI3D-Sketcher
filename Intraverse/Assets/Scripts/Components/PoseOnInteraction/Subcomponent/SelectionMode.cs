using DigitalTwinMaker.Scene;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.pose;
using UnityEngine;

namespace Dreamtime.Pose
{
    /// <summary>
    /// When user is pointing / hovering the object.
    /// </summary>
    public class SelectionMode : AbstractSymmetricalExclusivePoseMode
    {
        public const string STATE_NAME_RIGHT = "SELECTION_RIGHT";
        public const string STATE_NAME_LEFT = "SELECTION_LEFT";

        public SelectionMode(ComponentSkeletonPoseOnInteraction parentComponent, string iD) : base(parentComponent, iD, STATE_NAME_RIGHT, STATE_NAME_LEFT)
        {
        }

        public override void Setup()
        {
            base.Setup();
            AbstractAsset asset = this.parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;
            UMI3DNode node = gameObject.GetComponent<UMI3DNode>();

            this.rightState = PoseOnInteractionState.Create(STATE_NAME_RIGHT, node, this.PoseAnimator);
            this.rightState.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST));
            this.rightState.AddCondition((IPoseAnimatorActivationCondition)this.parentComponent.MagnitudeConditionRight & this.parentComponent.MagnitudeConditionBoundingSphereRight);

            this.leftState = PoseOnInteractionState.Create(STATE_NAME_LEFT, node, this.symmetricalPoseAnimator);
            this.leftState.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST));
            this.leftState.AddCondition((IPoseAnimatorActivationCondition)this.parentComponent.MagnitudeConditionLeft & this.parentComponent.MagnitudeConditionBoundingSphereLeft);
        }

        public override AbstractSubcomponentMessage GetInformation()
        {
            ComponentSkeletonPoseOnInteractionMessage.SelectionModeInformationSubcomponentMessage message = new();
            FillInformation(message);
            return message;
        }
    }
}