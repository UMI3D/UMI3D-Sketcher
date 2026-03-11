using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties
{
    [NodeLabel("Object/Interaction/Remove Interaction From Object")]
    public class RemoveInteraction : AbstractUMI3DNodeController
    {
        public RemoveInteraction(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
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

            UMI3DInteractable interactable = asset.DeclareInteraction(this, true, out Operation operation);
            this.TransactionDispatcher.AddIfNotNull(operation, true);

            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value);

            if (users is null)
            {
                this.TransactionDispatcher.AddIfNotNull(interactable.objectInteractions.Remove(interaction), true);
                this.TransactionDispatcher.AddIfNotNull(interactable.objectInteractions.Sync(), true);
            }
            else
            {
                foreach (UMI3DUser user in users)
                {
                    this.TransactionDispatcher.AddIfNotNull(interactable.objectInteractions.Remove(user, interaction), true);
                }
            }

            this.Outputs[1].Value = interactable;
            this.Outputs[0].TriggerObservers();
        }
    }
}