using Dreamtime.Pose;

namespace Dreamtime
{
    /// <summary>
    /// Message for <see cref="ComponentSkeletonPoseOnEvent"/>.
    /// </summary>
    public class ComponentSkeletonPoseOnEventMessage : AbstractComponentMessage
    {
        public class InformationMessage : ComponentSkeletonPoseOnEventMessage
        {
            public PoseSubcomponentMessage.InformationMessage pose;

            public string eventStartId = string.Empty;
            public string eventEndId = string.Empty;
            public string operationStartId = string.Empty;
            public string operationEndId = string.Empty;
        }

        public class PoseMessage : ComponentSkeletonPoseOnEventMessage
        {
            public PoseSubcomponentMessage poseMessage;
        }

        public class EventStartMessage : ComponentSkeletonPoseOnEventMessage
        {
            public string eventId = string.Empty;
        }

        public class EventEndMessage : ComponentSkeletonPoseOnEventMessage
        {
            public string eventId = string.Empty;
        }

        public class OperationStartMessage : ComponentSkeletonPoseOnEventMessage
        {
            public string operationId = string.Empty;
        }

        public class OperationEndMessage : ComponentSkeletonPoseOnEventMessage
        {
            public string operationId = string.Empty;
        }
    }
}