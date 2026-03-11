using DigitalTwinMaker.UI;
using Intraverse.GraphEditor.Common.Model;
using System.Collections;
using System.Collections.Generic;
using System.Security.AccessControl;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public class GraphAssetItem : AbstractAssetItem
    {
        private Graph graph = null;

        public ulong GraphId => graph?.Id ?? 0;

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
            defaultIcon = (AssetExplorerResource.FindIcon("GraphAsset"));
            shouldBeSaved = true;
        }

        public override bool CanInitDelete() => true;

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (ThumbnailItemUI, InlineItemUI) = UIManager.Instance.assetsPanel.CreateGraphUIItem(this);
            return (ThumbnailItemUI, InlineItemUI);
        }

        public override void InitDelete(bool updateAssetExplorer = true)
        {
            Intraverse.GraphEditor.Common.GraphEditor.controller.DeleteGraph(graph.Id);
        }

        public void SetGraph(Graph graph)
        {
            this.graph = graph;

            this.SetName(graph.Name, false);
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
