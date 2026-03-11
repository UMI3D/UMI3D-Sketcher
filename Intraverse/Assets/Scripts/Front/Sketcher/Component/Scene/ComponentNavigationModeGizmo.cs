using DigitalTwinMaker.UI;
using Intraverse.Common.Commands.Component;
using Intraverse.Front.Component;
using umi3d.common;
using UnityEngine;

namespace Intraverse.Front.Sketcher.Component.Scene
{
    public class ComponentNavigationModeGizmo : AbstractComponentGizmo
    {
        BoundsDto componentOmnscientBoudingBox;

        bool alwaysDraw;

        public ComponentNavigationModeGizmo(AssetGraphPanel asset, int componentId) : base(asset, componentId)
        {
            this.componentOmnscientBoudingBox = new();
        }

        protected internal override void OnComponentDataChanged(AbstractComponentMessage componentDescription)
        {
            if (componentDescription is not InformationGenericComponentMessage info)
                return;
            this.componentOmnscientBoudingBox.size = ((Vector3)info.properties["BoundingBoxSize"].Value).Dto();
            this.componentOmnscientBoudingBox.center = ((Vector3)info.properties["BoundingBoxCenter"].Value).Dto();
            this.alwaysDraw = ((bool)info.properties["OmniscientBoxGizmoEnable"].Value);
        }

        /// <summary>
        /// Always drawn.
        /// </summary>
        protected internal override void DrawGizmo()
        {
            if (this.alwaysDraw)
            {
                BoxGizmo.DisplayBox(this.Asset.transform, (this.componentOmnscientBoudingBox.center).Struct(), (this.componentOmnscientBoudingBox.size).Struct(), new Color(1, 0.8f, 0.2f));
            }
        }

        protected internal override void DrawGizmoSelected()
        {
            if (!this.alwaysDraw)
            {
                BoxGizmo.DisplayBox(this.Asset.transform, (this.componentOmnscientBoudingBox.center).Struct(), (this.componentOmnscientBoudingBox.size).Struct(), new Color(1, 0.8f, 0.2f));
            }
        }
    }
}