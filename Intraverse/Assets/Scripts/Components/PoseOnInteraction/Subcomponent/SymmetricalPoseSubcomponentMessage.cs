namespace Dreamtime.Pose
{
    public class SymmetricalPoseSubcomponentMessage : PoseSubcomponentMessage
    {
        public class InformationSymmetricalPoseSubcomponentMessage : PoseSubcomponentMessage.InformationMessage
        {
            public bool UseSymmetricalPose;
            public bool CreateSymmetricalPoseAutomatically;
            public string SymmetricalPoseAssetName;
        }

        public class SetUseSymmetricalPoseMessage : SymmetricalPoseSubcomponentMessage
        {
            public bool UseSymmetricalPose;
        }

        public class SetCreateSymmetricalPoseAutomaticallyMessage : SymmetricalPoseSubcomponentMessage
        {
            public bool CreateSymmetricalPoseAutomatically;
        }

        public class SetSymmetricalPoseAssetMessage : SymmetricalPoseSubcomponentMessage
        {
            public string SymmetricalPoseAssetName;
        }
    }
}