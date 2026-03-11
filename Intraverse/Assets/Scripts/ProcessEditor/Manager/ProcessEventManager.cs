using System;
using System.Collections.Generic;
using System.Linq;

namespace dtm.process.manager
{
    /// <summary>
    /// This class manages all <see cref="ProcessEvent"/>.
    /// </summary>
    public static class ProcessEventManager
    {
        #region Events

        public delegate void EventReceivedDelegate(ulong eventId, ulong userId, bool isAGoalSuccessOrFail);

        /// <summary>
        /// Event to suscribe to any <see cref="ProcessEvent"/> triggered.
        /// </summary>
        public static event EventReceivedDelegate OnEventReceived;

        public delegate void EventDeletedDelegate(ulong eventId);
        public delegate void ProcessEventDelegate(ProcessEvent ev);

        /// <summary>
        /// Event raised when a ProcessEvent is deleted.
        /// </summary>
        public static event EventDeletedDelegate OnEventDeleted;

        /// <summary>
        /// Event raise when a bindable event name change.
        /// </summary>
        public static event ProcessEventDelegate OnBindableEventNameModified;

        #endregion

        #region Fields

        private static readonly Dictionary<ulong, ProcessEvent> processEvents = new Dictionary<ulong, ProcessEvent>();

        public static List<ProcessEvent> ProcessEvents => processEvents.Values.OrderBy(ev => ev.Id).ToList();

        /// <summary>
        /// Events that are binded together
        /// </summary>
        private static readonly Dictionary<string, List<ProcessEvent>> bindedEvents = new Dictionary<string, List<ProcessEvent>>();

        /// <summary>
        /// Buffer to generate event Id, 0 cannot be a valid id as it refers to a null event.
        /// </summary>
        static ulong eventIdBuffer = 1;

        #endregion

        public static List<ProcessEvent> GetAllBindedEventByRef(ProcessEvent processEvent)
        {
            List<ProcessEvent> processEvents;
            if (bindedEvents.TryGetValue(processEvent.Name, out processEvents))
            {
                return processEvents;
            }

            return new List<ProcessEvent> { processEvent };
        }

        /// <summary>
        /// Notifies a <see cref="ProcessEvent"/> was done to send this notification to all nodes which are listening to.
        /// </summary>
        /// <param name="sendNode"></param>
        public static void NotifyEventNodeDone(ulong eventId, ulong userId, bool isGoalFailOrSuccess)
        {
            OnEventReceived?.Invoke(eventId, userId, isGoalFailOrSuccess);
        }

        /// <summary>
        /// Creates a new <see cref="ProcessEvent"/> and registers to the manager.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static ProcessEvent CreateNewEvent(string name, bool isFailEvent = false)
        {
            ulong id = GenerateProcessEventID();

            ProcessEvent ev = isFailEvent ? new ProcessFailEvent(id, name) : new ProcessEvent(id, name);
            processEvents.Add(id, ev);

            return ev;
        }

        /// <summary>
        /// Creates a new <see cref="ProcessEvent"/> with a forced id (if possible) and registers to the manager.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static ProcessEvent CreateNewEvent(ulong id, string name, bool isFailEvent)
        {
            if (processEvents.ContainsKey(id))
            {
                UnityEngine.Debug.LogError("YOu try a create an process event with an id already used, this should not happen.");
                return processEvents[id];
            }
            else
            {
                ProcessEvent ev = isFailEvent ? new ProcessFailEvent(id, name) : new ProcessEvent(id, name);
                processEvents.Add(id, ev);
                BindOrUnbindAssociateEventNodeTogetherByName(ev, name, false);
                return ev;
            }
        }

        /// <summary>
        /// Unregisters <see cref="ProcessEvent"/> to the manager.
        /// </summary>
        /// <param name="id"></param>
        public static void UnRegisterProcessEvent(ulong id)
        {
            if (processEvents.ContainsKey(id))
            {
                processEvents.Remove(id);

                try
                {
                    OnEventDeleted?.Invoke(id);
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogException(ex);
                }
            }
        }

        /// <summary>
        /// Gets a <see cref="ProcessEvent"/> with its id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static ProcessEvent GetEvent(ulong id)
        {
            if (processEvents.ContainsKey(id))
                return processEvents[id];
            else
                return null;
        }

        /// <summary>
        /// Get event associated to <paramref name="name"/> with the lowest id.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static ProcessEvent GetEventByName(string name)
        {
            if (processEvents.Count > 0)
            {
                return processEvents.Values.Where(ev => ev.Name == name).OrderBy(ev => ev.Id).FirstOrDefault();
            }
            {
                return null;
            }
        }

        /// <summary>
        /// Generates a unique id for a <see cref="ProcessEvent"/>.
        /// </summary>
        /// <returns></returns>
        public static ulong GenerateProcessEventID()
        {
            while (processEvents.ContainsKey(eventIdBuffer)) eventIdBuffer++;

            return eventIdBuffer;
        }

        /// <summary>
        /// Called when an event node sees its named change.
        /// Binds together to events with the same name, to make sure once they are called
        /// that they both trigger the event receiver
        /// </summary>
        /// <param name="name"></param>
        /// <exception cref="NotImplementedException"></exception>
        internal static void BindOrUnbindAssociateEventNodeTogetherByName(ProcessEvent newlyReNamedProcessEvent, string oldName, bool wasBindable)
        {
            if (newlyReNamedProcessEvent.isBindable == false && wasBindable)
            {
                if (bindedEvents.TryGetValue(oldName, out List<ProcessEvent> oldEvents))
                {
                    oldEvents.Remove(newlyReNamedProcessEvent);
                    if (oldEvents.Count == 1)
                    {
                        bindedEvents.Remove(oldName);
                    }
                }

                return;
            }

            if (newlyReNamedProcessEvent.isBindable)
            {
                string newName = newlyReNamedProcessEvent.Name;

                if (bindedEvents.TryGetValue(oldName, out List<ProcessEvent> oldBindedEventsByName))
                {
                    oldBindedEventsByName.Remove(newlyReNamedProcessEvent);
                    if (oldBindedEventsByName.Count == 1)
                    {
                        bindedEvents.Remove(oldName);
                    }
                }

                if (bindedEvents.TryGetValue(newName, out List<ProcessEvent> bindedEventsByName))
                {
                    bindedEventsByName.Add(newlyReNamedProcessEvent);
                }
                else
                {
                    List<ProcessEvent> newlyBindedProcessEvents = new() { newlyReNamedProcessEvent };

                    for (int i = 0; i < ProcessEvents.Count; i++)
                    {
                        if (ProcessEvents[i].isBindable == false) continue;

                        if (ProcessEvents[i].Name == newName)
                        {
                            if (ProcessEvents[i] == newlyReNamedProcessEvent) continue;

                            newlyBindedProcessEvents.Add(ProcessEvents[i]);
                        }
                    }

                    bindedEvents.Add(newName, newlyBindedProcessEvents);
                }
            }
        }

        internal static void Clear()
        {
            eventIdBuffer = 1;
            bindedEvents.Clear();
        }

        internal static void ProjectLoaded()
        {
            if (processEvents.Count == 0)
                eventIdBuffer = 1;
            else
                eventIdBuffer = ProcessEvents.Last().Id + 1;
        }

        internal static void NotifyBindableEventNameChanged(ProcessEvent ev)
        {
            OnBindableEventNameModified?.Invoke(ev);
        }
    }
}