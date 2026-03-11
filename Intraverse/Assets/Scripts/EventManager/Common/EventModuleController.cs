using System;
using System.Collections.Generic;

namespace Intraverse.EventModule.Common
{
    public static class EventModuleController
    {
        private static IntraverseEventManager controller;

        public static IntraverseEventManager Controller
        {
            get => controller;
            set
            {
                if (controller is not null)
                    throw new InvalidOperationException();

                controller = value;
                IntraverseEventManager.CollectionChanged += () =>
                {
                    OnCollectionChanged?.Invoke();
                };
            }
        }

        /// <inheritdoc/>
        public static void Load(string data) => Controller.Load(data);

        /// <inheritdoc/>
        public static string Save() => Controller.Save();

        /// <inheritdoc/>
        public static IEnumerable<IntraverseEvent> GetEvents() => Controller.GetEvents();

        public static IntraverseEvent GetEvent(ulong id) => Controller.GetEvent(id);

        /// <inheritdoc/>
        public static IEnumerable<T> GetEventsOfType<T>() where T : IntraverseEvent => Controller.GetEventsOfType<T>();

        /// <summary>
        /// Event sent when an event is added, deleted or renamed.
        /// </summary>
        public static event Action OnCollectionChanged;
    }
}
