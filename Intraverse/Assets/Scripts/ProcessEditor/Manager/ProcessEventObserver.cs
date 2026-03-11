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

        public override string observableId { get => observable != null ? observable.Id.ToString() : string.Empty; }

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
            observable?.Unsuscribe(this);
            observable = null;

            ProcessEventManager.OnBindableEventNameModified -= OnEventRenamed;
            ProcessEventManager.OnEventDeleted -= OnEventDeleted;
        }

        private void OnEventDeleted(ulong id)
        {
            if (id == observable?.Id)
            {
                ProcessEvent otherEv = null;
                if (observable.isBindable)
                {
                    otherEv = ProcessEventManager.ProcessEvents.Find(e => e.isBindable && e.Name == observable.Name);
                }

                SetEvent(otherEv != null ? otherEv.Id.ToString() : string.Empty, false);
            }
        }

        private void OnEventRenamed(ProcessEvent e)
        {
            if (observable == null || !observable.isBindable)
                return;

            if (observable.Name == e.Name)
            {
                var old = observable;

                observable = ProcessEventManager.GetEventByName(observable.Name);
                Debug.Assert(observable != null, "[ProcessEventObserver.OnEventNameModified] event should not be null : " + observable.Name);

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
                observable?.Unsuscribe(this);
                observable = null;

                if (triggerEventChanged)
                    this.objectChangedCallback?.Invoke();

                return;
            }

            ulong id = Convert.ToUInt64(eventId);

            if (observable != null)
            {
                if (observable.Id == id)
                    return;

                observable.Unsuscribe(this);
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
            while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading() || !ProcessEditorModel.Instance.IsLoaded)
                yield return null;

            ProcessEvent eventToSet = ProcessEventManager.GetEvent(eventId);

            if (eventToSet != null)
            {
                observable = eventToSet;

                CheckAssociateEvent(); // Not required, a security + can fix old save
                Debug.Assert(observable != null);

                observable.Suscribe(this);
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
            if (observable != null && observable.isBindable)
            {
                observable = ProcessEventManager.GetEventByName(observable.Name);
                Debug.Assert(observable != null, "[ProcessEventObserver.CheckAssociateEvent] event should not be null : " + observable.Name);
            }
        }

        public void OnEventTriggered(ProcessEvent e)
        {
            this.triggerAction?.Invoke();
        }

        #endregion
    }
}
