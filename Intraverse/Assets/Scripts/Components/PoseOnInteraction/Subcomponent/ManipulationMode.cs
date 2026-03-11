using DigitalTwinMaker.Scene;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.pose;
using UnityEngine;

namespace Dreamtime.Pose
{
    /// <summary>
    /// When user is holding / triggering the object.
    /// </summary>
    public class ManipulationMode : AbstractSymmetricalExclusivePoseMode
    {
        public const string STATE_NAME_RIGHT = "MANIPULATION_RIGHT";
        public const string STATE_NAME_LEFT = "MANIPULATION_LEFT";
        public float triggerDuration = 0f;

        public ManipulationMode(ComponentSkeletonPoseOnInteraction parentComponent, string iD) : base(parentComponent, iD, STATE_NAME_RIGHT, STATE_NAME_LEFT)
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

        private void SetTriggerDuration(float triggerDuration)
        {
            if (triggerDuration < 0)
                triggerDuration = 0;

            this.parentComponent.SetValueAndNotifyIfChanged(ref this.triggerDuration, triggerDuration);
        }

        public override void ReceiveMessage(AbstractSubcomponentMessage subcomponentMessage)
        {
            if (subcomponentMessage.ID != this.ID)
                return;

            switch (subcomponentMessage)
            {
                case ComponentSkeletonPoseOnInteractionMessage.ManipulationModeInformationSubcomponentMessage message:
                    {
                        base.ReceiveMessage(subcomponentMessage);
                        SetTriggerDuration(message.TriggerDuration);
                        return;
                    }
                case ComponentSkeletonPoseOnInteractionMessage.ManipulationPoseModeMessage.SetTriggerDurationMessage message:
                    {
                        SetTriggerDuration(message.TriggerDuration);
                        return;
                    }

                default:
                    base.ReceiveMessage(subcomponentMessage);
                    return;
            }
        }

        public override AbstractSubcomponentMessage GetInformation()
        {
            ComponentSkeletonPoseOnInteractionMessage.ManipulationModeInformationSubcomponentMessage message = new();
            FillInformation(message);
            return message;
        }

        protected void FillInformation(ComponentSkeletonPoseOnInteractionMessage.ManipulationModeInformationSubcomponentMessage message)
        {
            base.FillInformation(message);
            message.TriggerDuration = this.triggerDuration;
        }
    }
}
