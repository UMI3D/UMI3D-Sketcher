using System;
using System.Collections.Generic;

namespace Intraverse.EventModule.Common
{

    public interface IInternalEventController : IEventController
    {
        /// <summary>
        /// Load all <see cref="IntraverseEvent"/> from a save.
        /// </summary>
        /// <param name="data"></param>
        void Load(string data);

        /// <summary>
        /// Save all <see cref="IntraverseEvent"/> to a string.
        /// </summary>
        /// <param name="data"></param>
        string Save();

        void Clear();

        void ForceSetEventName(IntraverseEvent ev, string name);

        void ForceSetEventAwaitedValues(IntraverseEvent ev, List<(Type, string)> awaitedValues);

        /// <summary>
        /// Deletes an event not matter if<see cref="IntraverseEvent.canBeDeletedByUser"/> is true.
        /// </summary>
        /// <param name="entityId"></param>
        void ForceDeleteEvent(ulong entityId);

#if UNITY_REFERENCES

        IntraverseEvent GetOrCreateEvent(string name,
            ulong id = 0,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false);

        IntraverseEvent ForceCreateEvent(string name, UnityEngine.Events.UnityEvent unityEvent,
            ulong id,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false);

        IntraverseEvent GetOrCreateEvent<T0>(string name, UnityEngine.Events.UnityEvent<T0> unityEvent,
            ulong id = 0,
            string argName = null,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false);

        IntraverseEvent ForceCreateEvent<T0>(string name, UnityEngine.Events.UnityEvent<T0> unityEvent,
            ulong id,
            string argName = null,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false);

        IntraverseEvent ForceCreateEvent<T0, T1>(string name, UnityEngine.Events.UnityEvent<T0, T1> unityEvent,
            ulong id,
            string[] argsNames = null,
            bool canBeDeletedByUser = false,
            bool canBeModifiedByUser = false);
#endif
    }
}