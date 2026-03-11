namespace DigitalTwinMaker.Scene
{
    /// <summary>
    /// Part of component that could be isolated and is reusable.
    /// </summary>
    /// Receive its own messages.
    public abstract class AbstractSubcomponent
    {
        /// <summary>
        /// Component that owns the subcomponent.
        /// </summary>
        public AbstractComponent parentComponent;

        /// <summary>
        /// Unique ID of the subcomponent for binding the inspector.
        /// </summary>
        public string ID;

        protected AbstractSubcomponent(AbstractComponent parentComponent, string iD)
        {
            this.parentComponent = parentComponent;
            this.ID = iD;
            PlayAPI.onComponentModified.AddListener((component) =>
            {
                if (component.id == parentComponent.id)
                    OnParentComponentModified?.Invoke(component);
            });
        }

        /// <summary>
        /// Receive a message the same way an <see cref="AbstractComponent"/> does.
        /// </summary>
        /// <param name="message"></param>
        public abstract void ReceiveMessage(AbstractSubcomponentMessage message);

        /// <summary>
        /// Current state of the subcomponent as serializable information.
        /// </summary>
        /// <returns></returns>
        public abstract AbstractSubcomponentMessage GetInformation();

        public event System.Action<AbstractComponent> OnParentComponentModified;

        public abstract void Setup();

        public abstract void OnClear();
    }
}