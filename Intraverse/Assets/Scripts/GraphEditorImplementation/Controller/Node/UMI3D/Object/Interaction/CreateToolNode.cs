using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Create Tool")]
    public class CreateToolNode : AbstractUMI3DNodeController
    {
        private UMI3DInteractable tool;

        private UMI3DNode toolNode;

        public CreateToolNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
            if (this.GraphController.Context is null)
                return;

            string name = "CreateToolNode-Tool-" + System.Guid.NewGuid();

            GameObject toolGo = new(name);
            UMI3DScene scene = Object.FindAnyObjectByType<UMI3DScene>();
            toolGo.transform.SetParent(scene.transform);

            this.toolNode = toolGo.AddComponent<UMI3DNode>();
            this.tool = toolGo.AddComponent<UMI3DInteractable>();
            this.tool.Display.name = "Tool";
            this.tool.objectNodeId.SetValue(this.toolNode);

            this.TransactionDispatcher.AddIfNotNull(this.toolNode.GetLoadEntity(), true);
            this.TransactionDispatcher.AddIfNotNull(this.tool.GetLoadEntity(), true);

            this.Outputs[0].Value = this.tool;
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Create a tool, a tool is a group of interactions that can be projected to users.\n" +
                "A tool is not linked to an object.\n" +
                "You can add or remove interactions to this tool with Add Interaction To Tool/Remove Interaction To Tool nodes.\n" +
                "You can project or unproject a tool via Project Tool/Unproject Tool nodes.";

            this.Node.Color = GraphEditorColor.interactionColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Name", typeof(string))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .OnTrigger(SetToolName)
                    .Tooltip("Tool name")
                    .DefaultValue("Tool")
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Tool", typeof(AbstractTool))
                    .Tooltip("Tool created")
                    .Build()
            };
        }

        private void SetToolName(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            if (this.tool != null)
                this.tool.Display.name = anchor.TryConvertValue<string>();
        }

        public override void OnDelete()
        {
            base.OnDelete();

            if (this.tool == null || this.tool.gameObject == null)
                return;

            if (UMI3DEnvironment.Exists)
            {
                this.TransactionDispatcher.AddIfNotNull(this.tool.GetDeleteEntity(), true);
                this.TransactionDispatcher.AddIfNotNull(this.toolNode.GetDeleteEntity(), true);
            }

            if (Application.isPlaying)
                GameObject.Destroy(this.toolNode.gameObject);
            else
                GameObject.DestroyImmediate(this.toolNode.gameObject);

            this.tool = null;
        }
    }
}

