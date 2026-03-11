using Intraverse.Common;
using Intraverse.EventModule.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Intraverse.EventModule
{
    public class IntraverseEventManager : EntityCollection<IntraverseEvent>, IEventModuleController
    {
        static public event Action CollectionChanged;

        public override ulong Register(ulong key, IntraverseEvent entity)
        {
            ulong res = base.Register(key, entity);
            CollectionChanged?.Invoke();
            return res;
        }

        public override ulong Register(IntraverseEvent entity)
        {
            ulong res = base.Register(entity);
            CollectionChanged?.Invoke();
            return res;
        }

        public override void Unregister(ulong key)
        {
            base.Unregister(key);
            CollectionChanged?.Invoke();
        }

        internal void NotifyCollectionChanged() => CollectionChanged?.Invoke();

        #region IEventModuleController

        /// <inheritdoc/>
        public IEnumerable<IntraverseEvent> GetEvents() => GetEntities().OrderBy(e => e.Name);

        /// <inheritdoc/>
        public IntraverseEvent GetEvent(ulong id) => GetEntity(id);

        /// <inheritdoc/>
        public IEnumerable<T> GetEventsOfType<T>() where T : IntraverseEvent => GetEvents().Where(e => e is T).Cast<T>();

        /// <inheritdoc/>
        public void Load(string data)
        {
            Reset();

            try
            {
                Dictionary<ulong, IntraverseEvent> events = JsonConvert.DeserializeObject<Dictionary<ulong, IntraverseEvent>>(data, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All });

                foreach (IntraverseEvent ev in events.Values)
                {
                    if (ev.Id.HasValue)
                        Register(ev.Id.Value, ev);
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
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
                UnityEngine.Debug.LogException(ex);
            }

            return string.Empty;
        }

        public void Reset()
        {
            foreach (IntraverseEvent ev in GetEvents().ToArray())
            {
                ev.Dispose();
            }

            Debug.Assert(GetEvents().Count() == 0);

            Clear();
        }

        #endregion
    }
}

