using DigitalTwinMaker;
using System.Collections.Generic;

namespace dtm.process.manager
{
    public class ProcessEvent
    {
        #region Fields

        /// <summary>
        /// Event id.
        /// </summary>
        public ulong Id { get; private set; }

        private string name;

        /// <summary>
        /// Event name.
        /// </summary>
        public string Name
        {
            get => name;
            set
            {
                if (name == value) return;

                name = value;

                if (isBindable)
                {
                    ProcessEventManager.BindOrUnbindAssociateEventNodeTogetherByName(this, this.name, this.isBindable);
                    ProcessEventManager.NotifyBindableEventNameChanged(this);
                }
            }
        }

        /// <summary>
        /// If true, this event will raise all event with the same name when it will be trigger.
        /// </summary>
        public bool isBindable
        {
            get => _isBindable;
            set
            {
                if (value != _isBindable)
                {
                    _isBindable = value;
                    ProcessEventManager.BindOrUnbindAssociateEventNodeTogetherByName(this, Name, !isBindable);
                }
            }
        }

        private bool _isBindable = true;

        private readonly HashSet<IProcessEventObserver> suscribers = new HashSet<IProcessEventObserver>();

        #endregion

        #region Methods

        internal ProcessEvent(ulong id, string name)
        {
            this.Id = id;
            this.Name = name;
        }

        /// <summary>
        /// Suscribes to updates of this event.
        /// </summary>
        /// <param name="suscriber"></param>
        public void Suscribe(IProcessEventObserver suscriber)
        {
            if (!suscribers.Add(suscriber))
                Console.Log("This observer already suscribed for this event : " + Name, LOG_SEVERITY.Medium);
        }

        /// <summary>
        /// Unsuscribes to updates of this event.
        /// </summary>
        /// <param name="suscriber"></param>
        public void Unsuscribe(IProcessEventObserver suscriber)
        {
            if (!suscribers.Remove(suscriber))
                Console.Log("This observer did not suscribed for this event : " + Name + " : " + suscriber.GetHashCode(), LOG_SEVERITY.Medium);
        }

        /// <summary>
        /// Notifies all suscribers this event is raised.
        /// </summary>
        public void RaiseEvent(ulong userId, bool isGoalFailOrSuccess)
        {
            if (isBindable)
            {
                foreach (ProcessEvent processEvent in ProcessEventManager.GetAllBindedEventByRef(this))
                {
                    processEvent.RaiseBindedEvent(userId, isGoalFailOrSuccess);
                }
            }
            else
            {
                foreach (IProcessEventObserver suscriber in suscribers)
                {
                    suscriber.OnEventTriggered(this);
                }

                ProcessEventManager.NotifyEventNodeDone(Id, userId, isGoalFailOrSuccess);
            }
        }

        /// <summary>
        /// Raise event if it has the same name as another event
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="isGoalFailOrSuccess"></param>
        public void RaiseBindedEvent(ulong userId, bool isGoalFailOrSuccess)
        {
            foreach (IProcessEventObserver suscriber in suscribers)
            {
                suscriber.OnEventTriggered(this);
            }

            ProcessEventManager.NotifyEventNodeDone(Id, userId, isGoalFailOrSuccess);
        }

        /// <summary>
        /// Only deletes the event if you want it to be unregistered for the <see cref="ProcessEventManager"/>. 
        /// </summary>
        public void Delete()
        {
            ProcessEventManager.UnRegisterProcessEvent(Id);
        }

        #endregion
    }

    public class ProcessFailEvent : ProcessEvent
    {
        internal ProcessFailEvent(ulong id, string name) : base(id, name)
        {
        }
    }

    public interface IProcessEventObserver
    {
        public void OnEventTriggered(ProcessEvent e);
    }
}