using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Remove Interaction From Tool")]
    public class RemoveInteractionFromToolNode : AbstractNodeController
    {
        public RemoveInteractionFromToolNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Remove an interaction from a Tool.\n" +
                "A Tool can be created via a Create Tool node and an interaction via a Create Interaction node.\n"
                + "An interaction can be added via Add Interaction To Tool node.";

            this.Node.Color = GraphEditorColor.interactionColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Interaction", typeof(AbstractInteraction))
                    .ValueInteractable()
                    .Tooltip("Interaction to remove")
                    .Build(),
                CreateValueInAnchor("Tool", typeof(AbstractTool))
                    .ValueInteractable()
                    .Tooltip("Tool on which remove interaction")
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Interaction", typeof(AbstractInteraction))
                    .Tooltip("Interaction removed")
                    .Build(),
                CreateValueOutAnchor("Tool", typeof(AbstractTool))
                    .Tooltip("Tool (same object as set in input)")
                    .Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            AbstractTool tool = GraphObjectConverter.TryConvert<AbstractTool>(this.Inputs[2].Value);
            if (tool is null)
                return;

            AbstractInteraction interaction = GraphObjectConverter.TryConvert<AbstractInteraction>(this.Inputs[1].Value);
            if (interaction is null)
                return;

            try
            {
                Transaction transaction = new() { reliable = true };

                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value);

                if (users is null)
                {
                    transaction.AddIfNotNull(tool.objectInteractions.Remove(interaction));
                }
                else
                {
                    foreach (UMI3DUser user in users)
                    {
                        transaction.AddIfNotNull(tool.objectInteractions.Remove(user, interaction));
                    }
                }

                transaction.Dispatch();

                this.Outputs[1].Value = interaction;
                this.Outputs[2].Value = tool;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}