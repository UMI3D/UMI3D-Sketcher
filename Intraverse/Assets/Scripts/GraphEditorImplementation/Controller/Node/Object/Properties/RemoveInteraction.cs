using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties
{
    [NodeLabel("Object/Interaction/Remove Interaction From Object")]
    public class RemoveInteraction : AbstractNodeController
    {
        public RemoveInteraction(GraphController controller) : base(controller)
        {
            this.Node.Tooltip = "Remove an interaction from a " + GraphEditorName.abstractAssetName;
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
                    .Tooltip("Interaction to Remove")
                    .Build(),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Tooltip("Object from which remove interaction")
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Interactable", typeof(UMI3DInteractable))
                    .Tooltip("Interaction container")
                    .Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            AbstractAsset asset = GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[2].Value);
            if (asset is null)
                return;

            AbstractInteraction interaction = GraphObjectConverter.TryConvert<AbstractInteraction>(this.Inputs[1].Value);
            if (interaction is null)
                return;

            Transaction transaction = TransactionHelper.Create(true);

            UMI3DInteractable interactable = asset.DeclareInteraction(this, true, out Operation operation);
            transaction.AddIfNotNull(operation);

            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value);

            if (users is null)
            {
                transaction.AddIfNotNull(interactable.objectInteractions.Remove(interaction));
                transaction.AddIfNotNull(interactable.objectInteractions.Sync());
            }
            else
            {
                foreach (UMI3DUser user in users)
                {
                    transaction.AddIfNotNull(interactable.objectInteractions.Remove(user, interaction));
                }
            }

            transaction.Dispatch();

            this.Outputs[1].Value = interactable;
            this.Outputs[0].TriggerObservers();
        }
    }
}