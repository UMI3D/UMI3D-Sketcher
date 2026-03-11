using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Project Tool")]
    public class ProjectToolNode : AbstractUMI3DNodeController
    {
        private GraphAnchor toolInAnchor, usersInAnchor, triggerOutAnchor, toolOutAnchor;

        public ProjectToolNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Project a Tool to users. It means these users will have access to all tool interactions\n" +
                "These users won't have access to interactions added to 3D objects while the tool is projected on them.\n"
                + "A Tool can be unprojected via an Unproject Tool node.";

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
                    .Tooltip("Tool to project")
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
                    .Tooltip("Tool projected")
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
                    this.TransactionDispatcher.AddIfNotNull(tool.GetProjectTool(false), true);
                }
                else
                {
                    this.TransactionDispatcher.AddIfNotNull(tool.GetProjectTool(false, new HashSet<UMI3DUser>(users)), true);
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