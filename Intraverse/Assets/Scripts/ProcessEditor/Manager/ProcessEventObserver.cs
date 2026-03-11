using DigitalTwinMaker;
using System;
using System.Collections;
using UnityEngine;

namespace dtm.process.manager
{
    /// <summary>
    /// A class to listen to <see cref="ProcessEvent"/>. Handles a event renamed or deleted.
    /// </summary>
    public class ProcessEventObserver : AbstractProcessObserver<ProcessEvent>, IProcessEventObserver
    {
        #region Fields

        public override string observableId { get => this.observable != null ? this.observable.Id.ToString() : string.Empty; }

        #endregion

        #region Methods

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="triggerAction">Defines what to do <see cref="associatedEvent"/> is triggered</param>
        /// <param name="eventChangedCallback">Defines what to do when a new value is set for <see cref="associatedEvent"/></param>
        public ProcessEventObserver(Action triggerAction, Action eventChangedCallback) : base(triggerAction, eventChangedCallback)
        {
            ProcessEventManager.OnBindableEventNameModified += OnEventRenamed;
            ProcessEventManager.OnEventDeleted += OnEventDeleted;
        }

        /// <summary>
        /// Must to be call to delete this object, to remove all event listening.
        /// </summary>
        public override void Clear()
        {
            this.observable?.Unsuscribe(this);
            this.observable = null;

            ProcessEventManager.OnBindableEventNameModified -= OnEventRenamed;
            ProcessEventManager.OnEventDeleted -= OnEventDeleted;
        }

        private void OnEventDeleted(ulong id)
        {
            if (id == this.observable?.Id)
            {
                ProcessEvent otherEv = null;
                if (this.observable.isBindable)
                {
                    otherEv = ProcessEventManager.ProcessEvents.Find(e => e.isBindable && e.Name == this.observable.Name);
                }

                SetEvent(otherEv != null ? otherEv.Id.ToString() : string.Empty, false);
            }
        }

        private void OnEventRenamed(ProcessEvent e)
        {
            if (this.observable == null || !this.observable.isBindable)
                return;

            if (this.observable.Name == e.Name)
            {
                _ = this.observable;

                this.observable = ProcessEventManager.GetEventByName(this.observable.Name);
                Debug.Assert(this.observable != null, "[ProcessEventObserver.OnEventNameModified] event should not be null : " + this.observable.Name);

                // objectChangedCallback is not called to prevent from undesired editor focus.
            }
        }

        /// <summary>
        /// Setter for <see cref="associatedEvent"/>.
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="updatePlayAPI"></param>
        public void SetEvent(string eventId, bool triggerEventChanged)
        {
            if (string.IsNullOrEmpty(eventId))
            {
                this.observable?.Unsuscribe(this);
                this.observable = null;

                if (triggerEventChanged)
                    this.objectChangedCallback?.Invoke();

                return;
            }

            ulong id = Convert.ToUInt64(eventId);

            if (this.observable != null)
            {
                if (this.observable.Id == id)
                    return;

                this.observable.Unsuscribe(this);
            }

            TwinPlayer.StartCoroutine(SetEventCoroutine(id, triggerEventChanged));
        }

        /// <summary>
        /// Coroutine to wait for the end of a save loading to set an <see cref="ProcessEvent"/>
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="updatePlayAPI"></param>
        /// <returns></returns>
        private IEnumerator SetEventCoroutine(ulong eventId, bool triggerEventChanged)
        {
            while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
                yield return null;

            ProcessEvent eventToSet = ProcessEventManager.GetEvent(eventId);

            if (eventToSet != null)
            {
                this.observable = eventToSet;

                CheckAssociateEvent(); // Not required, a security + can fix old save
                Debug.Assert(this.observable != null);

                this.observable.Suscribe(this);
            }
            else
                Debug.Log("No event found with id " + eventId);

            if (triggerEventChanged)
                this.objectChangedCallback?.Invoke();
        }

        /// <summary>
        /// Make sure <see cref="associatedEvent"/> is set with the lowest id if it's bindable.
        /// </summary>
        private void CheckAssociateEvent()
        {
            if (this.observable != null && this.observable.isBindable)
            {
                this.observable = ProcessEventManager.GetEventByName(this.observable.Name);
                Debug.Assert(this.observable != null, "[ProcessEventObserver.CheckAssociateEvent] event should not be null : " + this.observable.Name);
            }
        }

        public void OnEventTriggered(ProcessEvent e)
        {
            this.triggerAction?.Invoke();
        }

        #endregion
    }
}
