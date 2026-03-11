using DigitalTwinMaker.UI;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public class GraphAssetItem : AbstractAssetItem
    {
        private Graph graph = null;

        public ulong GraphId => this.graph?.Id ?? 0;

        public string GraphType => this.graph?.Type ?? string.Empty;

        public GraphAssetItem(string name, bool canModify) : base(name, canModify)
        {
            Init();
        }

        public GraphAssetItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            Init();
        }

        public GraphAssetItem(string name, string id, Texture2D icon, bool canModify) : base(name, id, icon, canModify)
        {
            Init();
        }

        private void Init()
        {
            this.defaultIcon = (AssetExplorerResource.FindIcon("GraphIcon"));

            this.shouldBeSaved = true;
        }

        public override bool CanInitDelete() => true;

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = UIManager.Instance.assetsPanel.CreateGraphUIItem(this);
            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public override void InitDelete(bool updateAssetExplorer = true)
        {
            Intraverse.GraphEditor.Common.GraphEditor.controller.DeleteGraph(this.graph.Id);
        }

        public void SetGraph(Graph graph)
        {
            this.graph = graph;

            SetName(graph.Name, false);

            if (this.GraphType == IntraverseGraphTypes.REMOTE_GRAPH_TYPE)
                this.defaultIcon = (AssetExplorerResource.FindIcon("RemoteGraphIcon"));
            else
                this.defaultIcon = (AssetExplorerResource.FindIcon("GraphIcon"));
        }

        public override void SetName(string name, bool checkIfAllowed = true)
        {
            string oldName = this.AssetName;

            base.SetName(name, checkIfAllowed);

            if (oldName != this.AssetName && checkIfAllowed)
            {
                Intraverse.GraphEditor.Common.GraphEditor.controller.SetGraphProperties(new Graph(this.graph)
                {
                    Name = this.AssetName
                });
            }
        }
    }
}
