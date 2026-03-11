
namespace DigitalTwinMaker.Connector
{

    public abstract class AbstractSubscription
    {
        public IConnector subscribedTo;
        protected bool isSubscribed;

        /// <summary>
        /// Constructor. Adds the subscription to the connector and calls OnSubscription of this connector.
        /// </summary>
        /// <param name="connector">The connector to subscribe to.</param>
        public AbstractSubscription(IConnector connector)
        {
            this.isSubscribed = false;
            this.subscribedTo = connector;
        }

        /// <summary>
        /// Add the Subscription to the connector it is connected to. Call the OnSubscription of the connector.
        /// </summary>
        public void Subscribe()
        {
            if (!this.isSubscribed)
            {
                this.isSubscribed = true;

                this.subscribedTo.subscriptions.Add(this);

                this.subscribedTo.OnSubscription(this);
            }
        }

        /// <summary>
        /// Unsubscribe to the connector. Effectively removes itself from the subscriptions list of the connector, and calls the OnUnsubscription of this connector.
        /// </summary>
        public void Unsubscribe()
        {
            if (this.isSubscribed)
            {
                this.isSubscribed = false;

                this.subscribedTo.subscriptions.Remove(this);

                this.subscribedTo.OnUnsubscription(this);
            }
        }
    }
}