using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Add Interaction To Tool")]
    public class AddInteractionToToolNode : AbstractUMI3DNodeController
    {
        private GraphAnchor interactionInAnchor, toolInAnchor, usersInAnchor;

        private GraphAnchor triggerOutAnchor, interactionOutAnchor, toolOutAnchor;

        public AddInteractionToToolNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Add an interaction to a Tool.\n" +
                "A Tool can be created via a Create Tool node and an interaction via a Create Interaction node.\n"
                + "An interaction can be removed via Remove Interaction From Tool node.";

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
                    .Tooltip("Interaction to add")
                    .Build(out this.interactionInAnchor),
                CreateValueInAnchor("Tool", typeof(AbstractTool))
                    .ValueInteractable()
                    .Tooltip("Tool on which add interaction")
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
                    .Tooltip("Interaction added")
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

            AbstractTool tool = GraphObjectConverter.TryConvert<AbstractTool>(this.Inputs[2].Value);
            if (tool == null)
            {
                this.interactionOutAnchor.Value = this.toolOutAnchor.Value = null;
                return;
            }

            AbstractInteraction interaction = GraphObjectConverter.TryConvert<AbstractInteraction>(this.Inputs[1].Value);
            if (interaction == null)
            {
                this.interactionOutAnchor.Value = this.toolOutAnchor.Value = null;
                return;
            }

            try
            {
                IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();

                if (users is null)
                {
                    this.TransactionDispatcher.AddIfNotNull(tool.objectInteractions.Add(interaction), true);
                    this.TransactionDispatcher.AddIfNotNull(tool.objectInteractions.Sync(), true);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                    {
                        this.TransactionDispatcher.AddIfNotNull(tool.objectInteractions.Add(user, interaction), true);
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