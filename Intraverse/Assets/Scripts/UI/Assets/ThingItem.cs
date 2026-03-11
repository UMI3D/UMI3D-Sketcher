
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public class ThingItem : AbstractAssetItem
    {
        private GenericThing thing;
        private readonly IConnector connector;

        public ThingItem(IConnector connector, GenericThing thing, bool canModify) : base(thing.name, thing.id.ToString(), null, canModify)
        {
            this.Type = AssetType.DataSource;
            this.thing = thing;
            this.connector = connector;
            this.defaultIcon = AssetExplorerResource.FindIcon("DataSource");
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = AssetsPanel.Instance.CreateThingExplorerUIItem(this);
            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public DataSource GetThing()
        {
            return this.thing;
        }

        public void SetThing(GenericThing t) { this.thing = t; }

        public override void InitDelete(bool updateAssetExplorer = true)
        {
            return;
        }

        public override bool CanInitDelete()
        {
            return false;
        }
    }
}