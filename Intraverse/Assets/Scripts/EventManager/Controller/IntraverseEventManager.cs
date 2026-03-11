using Intraverse.Common;
using Intraverse.Common.Logging;
using Intraverse.EventModule.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.EventModule
{
    public class IntraverseEventManager : EntityCollection<IntraverseEvent>, IInternalEventController
    {
        /// <summary>
        /// A range of id is reserved for events defined by Sketcher.
        /// </summary>
        public const int RESERVED_EVENT_ID = 1000;

        public event Action OnCollectionChanged;
        public event Action<IntraverseEvent> OnEventAdded;
        public event Action<ulong> OnEventRemoved;
        public event Action<IntraverseEvent> OnEventUpdated;

        private readonly IGenericLogger logger;

        public IntraverseEventManager(IGenericLogger logger)
        {
            this.idBuffer = RESERVED_EVENT_ID;
            this.logger = logger;
        }

        public override void Clear()
        {
            base.Clear();
            this.idBuffer = RESERVED_EVENT_ID;
        }

        public override ulong Register(ulong key, IntraverseEvent entity)
        {
            ulong res = base.Register(key, entity);
            entity.Id = res;
            OnCollectionChanged?.Invoke();
            OnEventAdded?.Invoke(entity);
            return res;
        }

        public override ulong Register(IntraverseEvent entity)
        {
            //Base method call Register(ulong key, IntraverseEvent entity)
            //no need to add event call here
            ulong res = base.Register(entity);
            return res;
        }

        public override void Unregister(ulong key)
        {
            base.Unregister(key);
            OnCollectionChanged?.Invoke();
            OnEventRemoved?.Invoke(key);
        }

        private void NotifyCollectionChanged(IntraverseEvent intraverseEvent)
        {
            OnCollectionChanged?.Invoke();
            OnEventUpdated?.Invoke(intraverseEvent);
        }

        #region IEventController

        /// <inheritdoc/>
        public IEnumerable<IntraverseEvent> GetEvents() => GetEntities().OrderBy(e => e.Name);

        /// <inheritdoc/>
        public IntraverseEvent GetEvent(ulong id)
        {
            return GetEntity(id);
        }

        /// <inheritdoc/>
        public IEnumerable<T> GetEventsOfType<T>() where T : IntraverseEvent => GetEvents().Where(e => e is T).Cast<T>();

        public IntraverseEvent CreateEvent(string name, bool canBeDeletedByUser, bool canBeModifiedByUser)
        {
            IntraverseEvent newEvent = new(name, null, new(), canBeDeletedByUser, canBeModifiedByUser);

            newEvent.Id = Register(newEvent);

            OnEventAdded?.Invoke(newEvent);
            OnCollectionChanged?.Invoke();

            return newEvent;
        }

        public void SetEventName(ulong entityId, string name) => SetEventName(GetEvent(entityId), name);

        public void SetEventName(IntraverseEvent entity, string name)
        {
            if (entity == null)
            {
                this.logger.LogError("Impossible to set event name: entity is null.");
                return;
            }

            if (!entity.canBeModifiedByUser)
            {
                this.logger.LogError("Impossible to set event name: entity cannot be modified by user.");
                return;
            }

            ForceSetEventName(entity, name);
        }

        public void ForceSetEventName(IntraverseEvent entity, string name)
        {
            if (entity == null)
            {
                this.logger.LogError("Impossible to set event name: entity is null.");
                return;
            }

            if (entity.Name != name)
            {
                entity.Name = name;
                NotifyCollectionChanged(entity);
            }
        }

        public void SetEventAwaitedValues(ulong entityId, List<(Type, string)> awaitedValues)
        {
            IntraverseEvent entity = GetEvent(entityId);

            if (entity == null)
            {
                this.logger.LogError("Impossible to set event awaited values: entity is null.");
                return;
            }

            if (!entity.canBeModifiedByUser)
            {
                this.logger.LogError("Impossible to set event awaited values: entity cannot be modified by user.");
                return;
            }

            ForceSetEventAwaitedValues(entity, awaitedValues);
        }

        public void ForceSetEventAwaitedValues(IntraverseEvent entity, List<(Type, string)> awaitedValues)
        {
            if (entity == null)
            {
                this.logger.LogError("Impossible to set event awaited values: entity is null.");
                return;
            }

            entity.awaitedValues = awaitedValues;
            NotifyCollectionChanged(entity);
        }

        public void DeleteEvent(ulong entityId)
        {
            IntraverseEvent entity = GetEvent(entityId);

            if (entity == null)
            {
                this.logger.LogError("Impossible to set event awaited values: entity is null.");
                return;
            }

            if (!entity.canBeDeletedByUser)
            {
                this.logger.LogError("Impossible to delete event: entity cannot be deleted by user.");
                return;
            }

            Unregister(entityId);
        }

        #endregion

        #region IInternalEventController

        public void ForceDeleteEvent(ulong entityId)
        {
            IntraverseEvent entity = GetEvent(entityId);

            if (entity == null)
            {
                this.logger.LogError("Impossible to set event awaited values: entity is null.");
                return;
            }

            Unregister(entityId);
        }

        /// <inheritdoc/>
        public void Load(string data)
        {
            Clear();

            try
            {
                var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
                Dictionary<ulong, IntraverseEvent> events = JsonConvert.DeserializeObject<Dictionary<ulong, IntraverseEvent>>(data, settings);

                foreach (IntraverseEvent ev in events.Values)
                {
                    if (ev.Id.HasValue)
                        Register(ev.Id.Value, ev);
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError("Impossible to load events from save data.");
                this.logger.LogException(ex);
                Clear();
            }
        }

        /// <inheritdoc/>
        public string Save()
        {
            try
            {
                Dictionary<ulong, IntraverseEvent> events = new();

                foreach (IntraverseEvent ev in GetEvents())
                {
                    if (ev.Id.HasValue)
                        events[ev.Id.Value] = ev;
                }

                return JsonConvert.SerializeObject(events, Formatting.None, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All });
            }
            catch (Exception ex)
            {
                this.logger.LogError("Impossible to save events.");
                this.logger.LogException(ex);
            }

            return string.Empty;
        }

#if UNITY_REFERENCES

        public IntraverseEvent GetOrCreateEvent(string name,
            ulong id = 0,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false)
         => GetOrCreate(id, name, null, new(), canBeDeletedByUser, canBeModifiedByUser);

        public IntraverseEvent GetOrCreateEvent(string name,
            UnityEngine.Events.UnityEvent unityEvent,
            ulong id = 0,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false)
        {
            void Send(List<object> _) => unityEvent.Invoke();
            IntraverseEvent n = GetOrCreate(id, name, Send, new(), canBeDeletedByUser, canBeModifiedByUser);

            void Register() => n.Called(null);

            unityEvent.AddListener(Register);

            return n;
        }

        public IntraverseEvent ForceCreateEvent(string name,
            UnityEngine.Events.UnityEvent unityEvent,
            ulong id,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false)
        {
            IntraverseEvent ev = GetOrCreateEvent(name, unityEvent,
                id,
                canBeModifiedByUser,
                canBeModifiedByUser);

            if (ev.Id.Value != id)
            {
                Unregister(ev.Id.Value);
                _ = Register(id, ev);
                UnityEngine.Debug.Assert(id == ev.Id);
            }

            return ev;
        }

        public IntraverseEvent GetOrCreateEvent<T0>(string name,
            UnityEngine.Events.UnityEvent<T0> unityEvent,
            ulong id = 0,
            string argName = null,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false)
        {
            void Send(List<object> l)
            {
                var t0 = (T0)l[0];

                unityEvent.Invoke(t0);
            }

            List<(Type, string)> awaitedValues = new() { (typeof(T0), argName ?? "T0") };
            IntraverseEvent ev = GetOrCreate(id, name, Send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser);

            unityEvent.AddListener((t0) => ev.Called(new() { t0 }));

            return ev;
        }

        public IntraverseEvent ForceCreateEvent<T0>(string name,
            UnityEngine.Events.UnityEvent<T0> unityEvent,
            ulong id = 0,
            string argName = null,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false)
        {
            IntraverseEvent ev = GetOrCreateEvent<T0>(name, unityEvent, id, argName, canBeModifiedByUser, canBeModifiedByUser);

            if (ev.Id.Value != id)
            {
                Unregister(ev.Id.Value);
                Register(id, ev);
                UnityEngine.Debug.Assert(id == ev.Id);
            }

            return ev;
        }

        public IntraverseEvent GetOrCreateEvent<T0, T1>(string name,
            UnityEngine.Events.UnityEvent<T0, T1> unityEvent,
            ulong id = 0,
            string[] argsNames = null,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 2));

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];

                unityEvent.Invoke(t0, t1);
            }

            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1") };

            IntraverseEvent n = GetOrCreate(id, name, Send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser);
            unityEvent.AddListener((t0, t1) => n.Called(new() { t0, t1 }));

            return n;
        }

        public IntraverseEvent ForceCreateEvent<T0, T1>(string name,
            UnityEngine.Events.UnityEvent<T0, T1> unityEvent,
            ulong id,
            string[] argsNames = null,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false)
        {
            IntraverseEvent ev = GetOrCreateEvent<T0, T1>(name, unityEvent, id, argsNames, canBeModifiedByUser, canBeModifiedByUser);

            if (ev.Id.Value != id)
            {
                Unregister(ev.Id.Value);
                _ = Register(id, ev);
                UnityEngine.Debug.Assert(id == ev.Id);
            }

            return ev;
        }

        private IntraverseEvent GetOrCreate(ulong id,
            string name,
            Action<List<object>> send,
            List<(Type, string)> awaitedValues,
            bool canBeDeletedByUser,
            bool canBeModifiedByUser)

        {
            IntraverseEvent ev = (id != 0) ? GetEntity(id) : null;

            if (ev is null)
            {
                ev = new IntraverseEvent(name, send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser);
                ev.Id = Register(ev);
            }
            else
            {
                ev.Name = name;
                ev.send = send;
                ev.awaitedValues = awaitedValues;
                ev.canBeModifiedByUser = canBeModifiedByUser;
                ev.canBeDeletedByUser = canBeDeletedByUser;
                NotifyCollectionChanged(ev);
            }

            if (send is null)
                ev.send = (obj) => ev.Called(obj);

            return ev;
        }
#endif

        #endregion
    }
}

