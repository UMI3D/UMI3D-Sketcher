using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Utility
{
    [NodeLabel("Utility/Transform/Local To World Position")]
    public class LocalToWorldPositionNode : AbstractNodeController
    {
        private GraphAnchor assetAnchor, localPositionAnchor;

        public LocalToWorldPositionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Transforms position from local space to world space";
            this.Node.Color = GraphEditorColor.vectorColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(LocalToWorld)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Tooltip("Object to define local space. If null position won't be modified")
                    .Build(out this.assetAnchor),
                CreateValueInAnchor("Local Position", typeof(Vector3))
                    .ValueInteractable()
                    .Tooltip("Local position to transform")
                    .Build(out this.localPositionAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor("World", typeof(Vector3))
                    .Tooltip($"Local position transform to {GraphEditorName.abstractAssetName} space")
                    .Build()

            };
        }

        private void LocalToWorld(GraphAnchor anchor, object _)
        {
            AbstractAsset asset = this.assetAnchor.TryConvertValue<AbstractAsset>();
            Vector3 localPosition = this.localPositionAnchor.TryConvertValue<Vector3>();
            Vector3 worldPosition = localPosition;

            if (asset is not null)
            {
                worldPosition = asset.transform.TransformPoint(localPosition);
            }

            this.Outputs[1].Value = worldPosition;
            this.Outputs[0].TriggerObservers();
        }
    }
}