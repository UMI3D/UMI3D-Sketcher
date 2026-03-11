using Gfi.Utils.Json;
using System;

namespace DigitalTwinMaker
{
    [Serializable]
    public class DataSourceDescription : JsonEntity
    {
        public string connectorId;
        public int id;
        public string name;
        public bool isThing;
    }
}
