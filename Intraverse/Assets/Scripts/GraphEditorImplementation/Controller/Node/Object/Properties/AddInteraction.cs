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
    [NodeLabel("Object/Interaction/Add Interaction To Object")]
    public class AddInteraction : AbstractUMI3DNodeController
    {
        private HashSet<(AbstractInteraction interaction, IEnumerable<UMI3DUser> users)> interactions = new();

        private AbstractAsset asset;

        public AddInteraction(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
            this.Node.Tooltip = "Add an interaction to a " + GraphEditorName.abstractAssetName;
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
                    .Build(),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Tooltip("Object on which add interaction")
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Interactable", typeof(UMI3DInteractable))
                    .Tooltip("Interactable is the container of object interactions")
                    .Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            this.asset = GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[2].Value);
            if (this.asset is null)
                return;

            AbstractInteraction interaction = GraphObjectConverter.TryConvert<AbstractInteraction>(this.Inputs[1].Value);
            if (interaction is null)
                return;

            UMI3DInteractable interactable = this.asset.DeclareInteraction(this, true, out Operation operation);
            this.TransactionDispatcher.AddIfNotNull(operation, true);

            bool addToTransaction = operation is null; // Operation is a GetLoadEntity
            SetEntityProperty tmp;

            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value);

            if (users is null)
            {
                tmp = interactable.objectInteractions.Add(interaction);
                if (addToTransaction)
                    this.TransactionDispatcher.AddIfNotNull(tmp, true);
                tmp = interactable.objectInteractions.Sync();
                if (addToTransaction)
                    this.TransactionDispatcher.AddIfNotNull(tmp, true);
            }
            else
            {
                foreach (UMI3DUser user in users)
                {
                    tmp = interactable.objectInteractions.Add(user, interaction);
                    if (addToTransaction)
                        this.TransactionDispatcher.AddIfNotNull(tmp, true);
                }
            }

            this.interactions.Add((interaction, users));

            this.Outputs[1].Value = interactable;
            this.Outputs[0].TriggerObservers();
        }

        public override void OnDelete()
        {
            if (this.asset is null || this.GraphController.Context is null)
                return;

            UMI3DInteractable interactable = this.asset.DeclareInteraction(this, false, out Operation operation);
            this.TransactionDispatcher.AddIfNotNull(operation, true);

            foreach ((AbstractInteraction interaction, IEnumerable<UMI3DUser> users) in this.interactions)
            {
                if (interactable is not null)
                {
                    if (users is null)
                        this.TransactionDispatcher.AddIfNotNull(interactable.objectInteractions.Remove(interaction), true);
                    else
                    {
                        foreach (UMI3DUser user in users)
                        {
                            this.TransactionDispatcher.AddIfNotNull(interactable.objectInteractions.Remove(user, interaction), true);
                        }
                    }
                }
            }

            this.interactions.Clear();
        }
    }
}