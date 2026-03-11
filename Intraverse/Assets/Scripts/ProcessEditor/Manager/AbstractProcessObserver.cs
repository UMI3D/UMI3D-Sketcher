using System;

namespace dtm.process.manager
{
    /// <summary>
    /// Base class to observe <see cref="AbstractProcessOperation"/> and <see cref="ProcessEvent"/>.
    /// </summary>
    public abstract class AbstractProcessObserver<T>
    {
        #region Fields

        /// <summary>
        /// Object to observe.
        /// </summary>
        public T observable { get; protected set; }

        /// <summary>
        /// Id of <see cref="observable"/>, empty if null.
        /// </summary>
        public abstract string observableId { get; }

        /// <summary>
        /// Defines what to do if the <see cref="observable"/> is triggered.
        /// </summary>
        public Action triggerAction = null;

        /// <summary>
        /// Defines what to do when a new value is set for <see cref="observable"/>.
        /// </summary>
        public Action objectChangedCallback = null;

        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="triggerAction">Defines what to do <see cref="observable"/> is triggered</param>
        /// <param name="objectChangedCallback">Defines what to do when a new value is set for <see cref="observable"/></param>
        public AbstractProcessObserver(Action triggerAction, Action objectChangedCallback)
        {
            this.triggerAction = triggerAction;
            this.objectChangedCallback = objectChangedCallback;
        }

        /// <summary>
        /// Must to be call to delete this object, to remove all event listening.
        /// </summary>
        public abstract void Clear();
    }
}