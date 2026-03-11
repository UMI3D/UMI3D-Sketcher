using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Math
{
    [NodeLabel("Utility/Vector/Distance")]
    public class DistanceNode : AbstractNodeController
    {
        private GraphAnchor distanceNode;

        public DistanceNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Compute the distance between two objects";
            this.Node.Color = GraphEditorColor.vectorColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("A", typeof(AbstractAsset))
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("B", typeof(AbstractAsset))
                    .ValueInteractable()
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Distance", typeof(float))
                    .Tooltip("Distance in meter")
                    .Build(out this.distanceNode)
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            AbstractAsset a = GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[1].Value);
            AbstractAsset b = GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[2].Value);

            if (a && b)
                this.distanceNode.Value = Vector3.Distance(a.transform.position, b.transform.position);
            else
                this.distanceNode.Value = 0;

            this.Outputs[0].TriggerObservers();
        }
    }
}