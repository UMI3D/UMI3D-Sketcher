using System.Collections.Generic;

namespace DigitalTwinMaker.Assets
{
    public class AssetsGraphNode
    {
        public List<AssetItem> assetsList;

        public List<AssetsGraphNode> assetsNodeList;

        public AssetsGraphNode()
        {
            assetsList = new List<AssetItem>();
            assetsNodeList = new List<AssetsGraphNode>();
        }
    }
}