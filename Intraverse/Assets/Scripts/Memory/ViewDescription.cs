using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker
{
    [Serializable]
    public class ViewDescription : JsonEntity
    {
        public int id;
        public string name;

        public ViewNodeDescription root;

        public ViewDescription() { }
    }

    [Serializable]
    public class ViewNodeDescription : JsonEntity
    {
        public int id;
        public string name;

        public ViewNode.NODE_TYPE type;

        [SerializeReference]
        public List<ViewNodeDescription> childs = new();
    }

    [Serializable]
    public class CustomViewNodeDescription : ViewNodeDescription
    {
        public int layerId = -1;
    }

    [Serializable]
    public class ImportedViewNodeDescription : ViewNodeDescription
    {
        public string connectorId = "";
        public string layerName = "";
    }

    [Serializable]
    public class SqlViewNodeDescription : ViewNodeDescription
    {
        public string sql = "";
    }
}
