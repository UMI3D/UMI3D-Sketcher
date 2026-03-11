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
            AbstractAsset asset = parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;
            UMI3DNode node = gameObject.GetComponent<UMI3DNode>();

            rightState = PoseOnInteractionState.Create(STATE_NAME_RIGHT, node, PoseAnimator);
            rightState.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST));
            rightState.AddCondition((IPoseAnimatorActivationCondition)parentComponent.MagnitudeConditionRight & parentComponent.MagnitudeConditionBoundingSphereRight);

            leftState = PoseOnInteractionState.Create(STATE_NAME_LEFT, node, symmetricalPoseAnimator);
            leftState.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST));
            leftState.AddCondition((IPoseAnimatorActivationCondition)parentComponent.MagnitudeConditionLeft & parentComponent.MagnitudeConditionBoundingSphereLeft);
        }

        private void SetTriggerDuration(float triggerDuration)
        {
            if (triggerDuration < 0)
                triggerDuration = 0;

            parentComponent.SetValueAndNotifyIfChanged(ref this.triggerDuration, triggerDuration);
        }

        public override void ReceiveMessage(AbstractSubcomponentMessage subcomponentMessage)
        {
            if (subcomponentMessage.ID != ID)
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
            message.TriggerDuration = triggerDuration;
        }
    }
}
