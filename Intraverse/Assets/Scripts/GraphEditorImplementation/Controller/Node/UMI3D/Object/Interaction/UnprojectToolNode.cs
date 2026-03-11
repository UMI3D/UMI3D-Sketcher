using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Unproject Tool")]
    public class UnprojectToolNode : AbstractUMI3DNodeController
    {
        private GraphAnchor toolInAnchor, usersInAnchor;

        private GraphAnchor triggerOutAnchor, toolOutAnchor;

        public UnprojectToolNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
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
                    .Build(out this.toolInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Tool", typeof(AbstractTool))
                    .Tooltip("Tool unprojeted")
                    .Build(out this.toolOutAnchor),
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            AbstractTool tool = this.toolInAnchor.TryConvertValue<AbstractTool>();
            if (tool == null)
            {
                this.toolOutAnchor.Value = null;
                return;
            }

            try
            {
                IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();

                if (users is null)
                {
                    this.TransactionDispatcher.AddIfNotNull(tool.GetReleaseTool(), true);
                }
                else
                {
                    this.TransactionDispatcher.AddIfNotNull(tool.GetReleaseTool(new HashSet<UMI3DUser>(users)), true);
                }

                this.toolOutAnchor.Value = tool;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}