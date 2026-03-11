using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.pose;
using UnityEngine;

namespace Dreamtime.Pose
{
    /// <summary>
    /// When user is close to the object.
    /// </summary>
    public class ProximityMode : AbstractSymmetricalInclusivePoseMode
    {
        public const string STATE_NAME = "PROXIMITY";

        public ProximityMode(ComponentSkeletonPoseOnInteraction parentComponent, string iD) : base(parentComponent, iD)
        {
        }

        public override void Setup()
        {
            base.Setup();
            AbstractAsset asset = parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;
            UMI3DNode node = gameObject.GetComponent<UMI3DNode>();

            state = PoseOnInteractionState.Create(STATE_NAME, node, new List<UMI3DPoseAnimator> { PoseAnimator, symmetricalPoseAnimator });
            state.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO));
            state.poseAnimators[0].ActivationConditions.Add((IPoseAnimatorActivationCondition)parentComponent.MagnitudeConditionRight & parentComponent.MagnitudeConditionBoundingSphereRight);
            state.poseAnimators[1].ActivationConditions.Add((IPoseAnimatorActivationCondition)parentComponent.MagnitudeConditionLeft & parentComponent.MagnitudeConditionBoundingSphereLeft);
        }

        public override AbstractSubcomponentMessage GetInformation()
        {
            ComponentSkeletonPoseOnInteractionMessage.ProximityModeInformationSubcomponentMessage message = new();
            FillInformation(message);
            return message;
        }
    }
}