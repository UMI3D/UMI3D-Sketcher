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
            get => this.name;
            set
            {
                if (this.name == value) return;

                this.name = value;

                if (this.isBindable)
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
            get => this._isBindable;
            set
            {
                if (value != this._isBindable)
                {
                    this._isBindable = value;
                    ProcessEventManager.BindOrUnbindAssociateEventNodeTogetherByName(this, this.Name, !this.isBindable);
                }
            }
        }

        private bool _isBindable = true;

        private readonly HashSet<IProcessEventObserver> suscribers = new();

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
            if (!this.suscribers.Add(suscriber))
                Console.Log("This observer already suscribed for this event : " + this.Name, LOG_SEVERITY.Medium);
        }

        /// <summary>
        /// Unsuscribes to updates of this event.
        /// </summary>
        /// <param name="suscriber"></param>
        public void Unsuscribe(IProcessEventObserver suscriber)
        {
            if (!this.suscribers.Remove(suscriber))
                Console.Log("This observer did not suscribed for this event : " + this.Name + " : " + suscriber.GetHashCode(), LOG_SEVERITY.Medium);
        }

        /// <summary>
        /// Notifies all suscribers this event is raised.
        /// </summary>
        public void RaiseEvent(ulong userId, bool isGoalFailOrSuccess)
        {
            if (this.isBindable)
            {
                foreach (ProcessEvent processEvent in ProcessEventManager.GetAllBindedEventByRef(this))
                {
                    processEvent.RaiseBindedEvent(userId, isGoalFailOrSuccess);
                }
            }
            else
            {
                foreach (IProcessEventObserver suscriber in this.suscribers)
                {
                    suscriber.OnEventTriggered(this);
                }

                ProcessEventManager.NotifyEventNodeDone(this.Id, userId, isGoalFailOrSuccess);
            }
        }

        /// <summary>
        /// Raise event if it has the same name as another event
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="isGoalFailOrSuccess"></param>
        public void RaiseBindedEvent(ulong userId, bool isGoalFailOrSuccess)
        {
            foreach (IProcessEventObserver suscriber in this.suscribers)
            {
                suscriber.OnEventTriggered(this);
            }

            ProcessEventManager.NotifyEventNodeDone(this.Id, userId, isGoalFailOrSuccess);
        }

        /// <summary>
        /// Only deletes the event if you want it to be unregistered for the <see cref="ProcessEventManager"/>. 
        /// </summary>
        public void Delete()
        {
            ProcessEventManager.UnRegisterProcessEvent(this.Id);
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