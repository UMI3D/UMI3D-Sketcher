using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Unproject Tool")]
    public class UnprojectToolNode : AbstractNodeController
    {
        public UnprojectToolNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Unproject a Tool. \n" +
                "A Tool can be projected via an Project Tool node.";

            this.Node.Color = GraphEditorColor.interactionColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Tool", typeof(AbstractTool))
                    .ValueInteractable()
                    .Tooltip("Tool to unproject")
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Tool", typeof(AbstractTool))
                    .Tooltip("Tool unprojeted")
                    .Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            AbstractTool tool = GraphObjectConverter.TryConvert<AbstractTool>(this.Inputs[1].Value);
            if (tool is null)
                return;

            try
            {
                Transaction transaction = new() { reliable = true };

                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[2].Value);

                if (users is null)
                {
                    transaction.AddIfNotNull(tool.GetReleaseTool());
                }
                else
                {
                    transaction.AddIfNotNull(tool.GetReleaseTool(new HashSet<UMI3DUser>(users)));
                }

                transaction.Dispatch();

                this.Outputs[1].Value = tool;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}