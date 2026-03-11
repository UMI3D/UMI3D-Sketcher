using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Remove Interaction From Tool")]
    public class RemoveInteractionFromToolNode : AbstractUMI3DNodeController
    {
        private GraphAnchor interactionInAnchor, toolInAnchor, usersInAnchor;

        private GraphAnchor triggerOutAnchor, interactionOutAnchor, toolOutAnchor;

        public RemoveInteractionFromToolNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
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
                    .Build(out this.interactionInAnchor),
                CreateValueInAnchor("Tool", typeof(AbstractTool))
                    .ValueInteractable()
                    .Tooltip("Tool on which remove interaction")
                    .Build(out this.toolInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Interaction", typeof(AbstractInteraction))
                    .Tooltip("Interaction removed")
                    .Build(out this.interactionOutAnchor),
                CreateValueOutAnchor("Tool", typeof(AbstractTool))
                    .Tooltip("Tool (same object as set in input)")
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
                this.interactionOutAnchor.Value = null;
                this.toolOutAnchor.Value = null;
                return;
            }

            AbstractInteraction interaction = this.interactionInAnchor.TryConvertValue<AbstractInteraction>();
            if (interaction == null)
            {
                this.interactionOutAnchor.Value = null;
                this.toolOutAnchor.Value = null;
                return;
            }

            try
            {
                IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();

                if (users is null)
                {
                    this.TransactionDispatcher.AddIfNotNull(tool.objectInteractions.Remove(interaction), true);
                    this.TransactionDispatcher.AddIfNotNull(tool.objectInteractions.Sync(), true);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                    {
                        this.TransactionDispatcher.AddIfNotNull(tool.objectInteractions.Remove(user, interaction), true);
                    }
                }

                this.interactionOutAnchor.Value = interaction;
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