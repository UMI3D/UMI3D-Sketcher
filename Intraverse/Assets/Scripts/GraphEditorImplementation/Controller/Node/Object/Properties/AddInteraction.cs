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
    [NodeLabel("Object/Interaction/Add Interaction To Object")]
    public class AddInteraction : AbstractNodeController
    {
        private HashSet<(AbstractInteraction interaction, IEnumerable<UMI3DUser> users)> interactions = new();

        private AbstractAsset asset;

        public AddInteraction(GraphController controller) : base(controller)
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

            Transaction transaction = TransactionHelper.Create(true);

            UMI3DInteractable interactable = this.asset.DeclareInteraction(this, true, out Operation operation);
            transaction.AddIfNotNull(operation);

            bool addToTransaction = operation is null; // Operation is a GetLoadEntity
            SetEntityProperty tmp;

            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value);

            if (users is null)
            {
                tmp = interactable.objectInteractions.Add(interaction);
                if (addToTransaction)
                    transaction.AddIfNotNull(tmp);
                tmp = interactable.objectInteractions.Sync();
                if (addToTransaction)
                    transaction.AddIfNotNull(tmp);
            }
            else
            {
                foreach (UMI3DUser user in users)
                {
                    tmp = interactable.objectInteractions.Add(user, interaction);
                    if (addToTransaction)
                        transaction.AddIfNotNull(tmp);
                }
            }

            this.interactions.Add((interaction, users));

            transaction.Dispatch();

            this.Outputs[1].Value = interactable;
            this.Outputs[0].TriggerObservers();
        }

        public override void OnDelete()
        {
            if (this.asset is null || this.GraphController.Context is null)
                return;

            Transaction t = TransactionHelper.Create(true);

            UMI3DInteractable interactable = this.asset.DeclareInteraction(this, false, out Operation operation);
            t.AddIfNotNull(operation);

            foreach ((AbstractInteraction interaction, IEnumerable<UMI3DUser> users) in this.interactions)
            {
                if (interactable is not null)
                {
                    if (users is null)
                        t.AddIfNotNull(interactable.objectInteractions.Remove(interaction));
                    else
                    {
                        foreach (UMI3DUser user in users)
                        {
                            t.AddIfNotNull(interactable.objectInteractions.Remove(user, interaction));
                        }
                    }
                }
            }

            this.interactions.Clear();

            TransactionHelper.Dispatch(t);
        }
    }
}