using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Properties
{
    [NodeLabel("Object/Properties/Get Object Transform")]
    public class GetObjectTransformNode : AbstractNodeController
    {
        public GetObjectTransformNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = "Get " + GraphEditorName.umi3dNodeName + " transform when this node is triggered.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("").OnTrigger(Trigger).Build(),
                CreateValueInAnchor(GraphEditorName.umi3dNodeName, typeof(UMI3DNode))
                    .ValueInteractable()
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("World Position", typeof(Vector3))
                    .DefaultValue(Vector3.zero)
                    .Build(),
                CreateValueOutAnchor("Local Position", typeof(Vector3))
                    .DefaultValue(Vector3.zero)
                    .Build(),
                CreateValueOutAnchor("Word Rotation", typeof(Quaternion))
                    .DefaultValue(Quaternion.identity)
                    .Build(),
                CreateValueOutAnchor("Local Rotation", typeof(Quaternion))
                    .DefaultValue(Quaternion.identity)
                    .Build(),
                CreateValueOutAnchor("World Scale", typeof(Vector3))
                    .DefaultValue(Vector3.one)
                    .Build(),
                CreateValueOutAnchor("Local Scale", typeof(Vector3))
                    .DefaultValue(Vector3.one)
                    .Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            UMI3DNode node = GraphObjectConverter.TryConvert<UMI3DNode>(this.Inputs[1].Value);

            if (node == null)
            {
                this.Outputs[1].Value = this.Outputs[2].Value = Vector3.zero;
                this.Outputs[3].Value = this.Outputs[4].Value = Quaternion.identity;
                this.Outputs[5].Value = this.Outputs[6].Value = Vector3.one;

                return;
            }

            this.Outputs[1].Value = node.transform.position;
            this.Outputs[2].Value = node.transform.localPosition;
            this.Outputs[3].Value = node.transform.rotation;
            this.Outputs[4].Value = node.transform.localRotation;
            this.Outputs[5].Value = node.transform.lossyScale;
            this.Outputs[6].Value = node.transform.localScale;

            this.Outputs[0].TriggerObservers();
        }
    }
}