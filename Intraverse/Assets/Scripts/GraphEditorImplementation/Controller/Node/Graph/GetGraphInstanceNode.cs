using DigitalTwinMaker.Component;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Controller.Node
{
    [NodeLabel("Graph/Get Graph Instance")]
    public class GetGraphInstanceNode : AbstractNodeController
    {
        private GraphAnchor graphInAnchor, object3DInAnchor;
        private GraphAnchor triggerOutAnchor, graphInstanceOutAnchor;

        public GetGraphInstanceNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Try to get a graph on a 3D object.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(TryGetGraph)
                    .Build(),
                CreateValueInAnchor("Graph Type", typeof(Graph))
                    .ValueInteractable()
                    .Tooltip("Type of graph to try to get on object 3d")
                    .Build(out this.graphInAnchor),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Tooltip("3D object which should have a graph of type Graph Type.\n"
                    + " Returns the first graph found if the object has several instance of type Graph Type.")
                    .Build(out this.object3DInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Instance", typeof(IGraphController))
                    .Tooltip("Instance of the graph got on object 3D. Can be null.")
                    .Build(out this.graphInstanceOutAnchor),
            };
        }

        private void TryGetGraph(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            AbstractAsset asset = this.object3DInAnchor.TryConvertValue<AbstractAsset>();
            ulong graphTypeId = this.graphInAnchor.TryConvertValue<ulong>();

            if (asset != null && graphTypeId != 0)
            {
                ComponentGraph graphComponent = null;

                foreach (AbstractComponent component in asset.Components)
                {
                    if (component is ComponentGraph cg && cg.GraphTemplateId == graphTypeId)
                    {
                        graphComponent = cg;
                        break;
                    }
                }

                this.graphInstanceOutAnchor.Value = graphComponent?.Controller ?? null;
            }
            else
            {
                this.graphInstanceOutAnchor.Value = null;
            }

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}
