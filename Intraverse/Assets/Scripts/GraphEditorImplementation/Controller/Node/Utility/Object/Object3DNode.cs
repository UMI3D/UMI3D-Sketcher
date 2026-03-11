using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Utility
{
    [NodeLabel("Utility/Object/Object 3D")]
    public class Object3DNode : AbstractNodeController
    {
        public Object3DNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "A node to get a scene 3D object";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .OnTrigger((a, o) =>
                    {
                        a.Value = this.Outputs[0].Value = GraphObjectConverter.TryConvert<AbstractAsset>(o);
                    })
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Value", typeof(AbstractAsset))
                    .Build()
            };
        }
    }
}