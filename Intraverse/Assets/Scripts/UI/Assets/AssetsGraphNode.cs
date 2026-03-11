using System.Collections.Generic;

namespace DigitalTwinMaker.Assets
{
    public class AssetsGraphNode
    {
        public List<AssetItem> assetsList;

        public List<AssetsGraphNode> assetsNodeList;

        public AssetsGraphNode()
        {
            this.assetsList = new List<AssetItem>();
            this.assetsNodeList = new List<AssetsGraphNode>();
        }
    }
}