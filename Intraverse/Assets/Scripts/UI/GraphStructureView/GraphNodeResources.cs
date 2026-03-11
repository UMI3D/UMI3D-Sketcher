using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace dtm.graphview
{
    public class GraphNodeResources : inetum.unityUtils.SingleBehaviour<GraphNodeResources>
    {

        /// <summary>
        /// List of resources to display <see cref="AbstractGraphNodeView"/>
        /// </summary>
        public List<NodeResource> nodeResources = new List<NodeResource>();

        /// <summary>
        /// Returns the element to display the <see cref="AbstractProcessNode"/> in the graph view and its inspector if it is a <see cref="IEditableInInspector"></see>.
        /// </summary>
        /// <param name="nodeType"></param>
        /// <returns></returns>
        public (VisualTreeAsset, VisualTreeAsset) GetNodeVisualTreeAsset(string nodeType)
        {
            nodeType = nodeType.Split('.').Last();

            NodeResource nodeResource = nodeResources.Find(r => r.nodeType == nodeType);
            if (nodeResource != null)
                return (nodeResource.asset, nodeResource.inspector);
            else
                return (null, null);
        }

    }

    [Serializable]
    public class NodeResource
    {
        public string nodeType;
        public VisualTreeAsset asset;
        public VisualTreeAsset inspector;
    }

}
