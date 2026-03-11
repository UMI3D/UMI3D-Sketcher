namespace Dreamtime.Pose
{
    /// <summary>
    /// Available mode settings in the component.
    /// </summary>
    public abstract class AbstractPoseModeSubcomponent : SymmetricalPoseSubcomponent
    {
        /// <summary>
        /// If mode should be used in transition graph or not.
        /// </summary>
        public bool enabled;

        /// <summary>
        /// Associated state in the animator state machine.
        /// </summary>
        public PoseOnInteractionState state;

        protected new ComponentSkeletonPoseOnInteraction parentComponent => (ComponentSkeletonPoseOnInteraction)base.parentComponent;

        protected AbstractPoseModeSubcomponent(ComponentSkeletonPoseOnInteraction parentComponent, string iD) : base(parentComponent, iD)
        {
        }

        protected virtual void SetEnableMode(bool enable)
        {
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.enabled, enable);

            ComponentSkeletonPoseOnInteraction component = this.parentComponent;
            component.UpdateGraph();
        }

        protected PoseResource poseResource;

        public override AbstractSubcomponentMessage GetInformation()
        {
            ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage message = new();
            FillInformation(message);
            return message;
        }

        protected void FillInformation(ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage message)
        {
            base.FillInformation(message);
            message.Enable = this.enabled;
        }

        public override void ReceiveMessage(AbstractSubcomponentMessage subcomponentMessage)
        {
            if (subcomponentMessage.ID != this.ID)
                return;

            switch (subcomponentMessage)
            {
                case ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage message:
                    {
                        base.ReceiveMessage(subcomponentMessage);
                        SetEnableMode(message.Enable);
                        return;
                    }

                case ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.SetEnableModeMessage message:
                    {
                        SetEnableMode(message.Enable);
                        return;
                    }

                default:
                    base.ReceiveMessage(subcomponentMessage);
                    return;
            }
        }
    }
}