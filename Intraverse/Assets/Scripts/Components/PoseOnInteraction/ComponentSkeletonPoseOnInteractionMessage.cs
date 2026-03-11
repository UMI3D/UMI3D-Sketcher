using Dreamtime.Pose;
using Gfi.Utils.Json;
using System;
using umi3d.common.userCapture.pose;

public class ComponentSkeletonPoseOnInteractionMessage : AbstractComponentMessage
{
    public class InformationMessage : ComponentSkeletonPoseOnInteractionMessage
    {
        public bool IsSymmetryHandled;

        public string OriginBoneName;
        public string OriginBoneCoupleName;
        public float ActivationDistance;
        public bool IgnoreHeightInDistance;

        public ProximityModeInformationSubcomponentMessage ProximityPoseMode;
        public SelectionModeInformationSubcomponentMessage SelectionPoseMode;
        public ManipulationModeInformationSubcomponentMessage ManipulationPoseMode;
    }

    public class SetIsSymmetryHandled : ComponentSkeletonPoseOnInteractionMessage
    {
        public bool IsSymmetryHandled;
    }

    public class SetOriginBoneMessage : ComponentSkeletonPoseOnInteractionMessage
    {
        public string OriginBoneName;
    }

    public class SetOriginBoneCoupleMessage : ComponentSkeletonPoseOnInteractionMessage
    {
        public string OriginBoneCoupleName;
    }

    public class SetActivationDistanceMessage : ComponentSkeletonPoseOnInteractionMessage
    {
        public float ActivationDistance;
    }

    public class SetIgnoreHeightInDistanceMessage : ComponentSkeletonPoseOnInteractionMessage
    {
        public bool IgnoreHeightInDistance;
    }

    [Serializable]
    public class PoseModeSubcomponentMessage : SymmetricalPoseSubcomponentMessage
    {
        public class InformationPoseModeSubcomponentMessage : SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage
        {
            public bool Enable;
        }

        public class SetEnableModeMessage : PoseModeSubcomponentMessage
        {
            public bool Enable;
        }
    }

    public class ProximityModeInformationSubcomponentMessage : PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage
    { }

    public class SelectionModeInformationSubcomponentMessage : PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage
    { }

    public class ManipulationPoseModeMessage : PoseModeSubcomponentMessage
    {
        public class SetTriggerDurationMessage : PoseModeSubcomponentMessage
        {
            public float TriggerDuration;
        }
    }

    public class ManipulationModeInformationSubcomponentMessage : PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage
    {
        public float TriggerDuration;
    }
}