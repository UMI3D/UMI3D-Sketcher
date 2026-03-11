using System.Collections.Generic;
using System.IO;

namespace DigitalTwinMaker.Connector
{

    public interface IConnector : IDiffSave
    {
        string connectorId { get; set; }
        string connectorVersion { get; set; }
        IConnectorCreationInfo info { get; set; }

        public string GetName();

        List<AbstractSubscription> subscriptions { get; set; }
        void OnSubscription(AbstractSubscription subscription);
        void OnUnsubscription(AbstractSubscription subscription);
    }

    public interface ILocalResources
    {
        List<FileInfo> GetResourcesToSave();
    }

}