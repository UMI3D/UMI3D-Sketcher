using DigitalTwinMaker.Connector;


namespace DigitalTwinMaker.Scene
{
    public class ConnectorLayer : Layer
    {
        public IPlmConnector connector;

        public ConnectorLayer(string name, IPlmConnector connector, int id = -1)
            : base(name, id, true)
        {
            this.connector = connector;

            TwinPlayer.Instance.AddLayer(this);

            PlayAPI.OnLayerAdded(this);
        }

        public override bool Rename(string newName)
        {
            return false;
        }

        public override void GetDeleted()
        {
            // Can't delete a ConnectorLayer
        }

        public override bool IsImported()
        {
            return true;
        }
    }
}