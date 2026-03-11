using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Project Tool")]
    public class ProjectToolNode : AbstractNodeController
    {
        public ProjectToolNode(IGraphController controller) : base(controller)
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
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Tool", typeof(AbstractTool))
                    .Tooltip("Tool projected")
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
                    transaction.AddIfNotNull(tool.GetProjectTool(false));
                }
                else
                {
                    transaction.AddIfNotNull(tool.GetProjectTool(false, new HashSet<UMI3DUser>(users)));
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