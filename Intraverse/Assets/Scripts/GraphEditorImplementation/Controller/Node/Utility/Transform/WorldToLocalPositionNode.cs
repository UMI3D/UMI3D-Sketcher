using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Utility
{
    [NodeLabel("Utility/Transform/World To Local Position")]
    public class WorldToLocalPositionNode : AbstractNodeController
    {
        private GraphAnchor assetAnchor, worldPositionAnchor;

        public WorldToLocalPositionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Transforms position from world space to local space";
            this.Node.Color = GraphEditorColor.vectorColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(WorldToLocal)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Tooltip("Object to define local space. If null position won't be modified")
                    .Build(out this.assetAnchor),
                CreateValueInAnchor("World Position", typeof(Vector3))
                    .ValueInteractable()
                    .Tooltip("World position to transform")
                    .Build(out this.worldPositionAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor("Local", typeof(Vector3))
                    .Tooltip($"World position transform to {GraphEditorName.abstractAssetName} space")
                    .Build()
                   
            };
        }

        private void WorldToLocal(GraphAnchor anchor, object _)
        {
            AbstractAsset asset = this.assetAnchor.TryConvertValue<AbstractAsset>();
            Vector3 worldPosition = this.worldPositionAnchor.TryConvertValue<Vector3>();
            Vector3 localPosition = worldPosition;

            if (asset is not null)
            {
                localPosition = asset.transform.InverseTransformPoint(worldPosition);
            }

            this.Outputs[1].Value = localPosition;
            this.Outputs[0].TriggerObservers();
        }
    }
}