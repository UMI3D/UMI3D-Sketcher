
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
            (ThumbnailItemUI, InlineItemUI) = AssetsPanel.Instance.CreateThingExplorerUIItem(this);
            return (ThumbnailItemUI, InlineItemUI);
        }

        public DataSource GetThing()
        {
            return thing;
        }

        public void SetThing(GenericThing t) { thing = t; }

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