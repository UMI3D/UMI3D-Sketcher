using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Set Interaction Distance")]
    public class SetInteractionDistanceNode : AbstractUMI3DNodeController
    {
        private GraphAnchor interactableAnchor, distanceAnchor, usersAnchor;

        private HashSet<UMI3DInteractable> interactableModified = new();

        public SetInteractionDistanceNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Set a distance to interact with an object.\n" +
                GraphEditorName.nodeOnlyWorkWhenServerLaunched;
            this.Node.Color = GraphEditorColor.interactionColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(SetDistance)
                    .Build(),
                CreateValueInAnchor("Interactable", typeof(UMI3DInteractable))
                    .Tooltip("Interactable is the container of object interactions.\nIt can be get from a Add Interaction To Object node")
                    .Build(out this.interactableAnchor),
                CreateValueInAnchor("Distance", typeof(float))
                    .Tooltip("Maximum distance to interaction with an object. Negative value sets this distance to infinity.")
                    .DefaultValue(-1f)
                    .ValueInteractable()
                    .Build(out this.distanceAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void SetDistance(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            UMI3DInteractable interactable = this.interactableAnchor.TryConvertValue<UMI3DInteractable>();

            if (interactable != null)
            {
                this.interactableModified.Add(interactable);

                float distance = this.distanceAnchor.TryConvertValue<float>();
                IEnumerable<UMI3DUser> users = this.usersAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();

                if (users is null)
                {
                    this.TransactionDispatcher.AddIfNotNull(interactable.interactionDistance.SetValue(distance), true);
                    this.TransactionDispatcher.AddIfNotNull(interactable.interactionDistance.Sync(), true);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                        this.TransactionDispatcher.AddIfNotNull(interactable.interactionDistance.SetValue(user, distance), true);
                }
            }

            this.Outputs[0].TriggerObservers();
        }

        public override void OnDelete()
        {
            base.OnDelete();

            foreach (UMI3DInteractable interactable in this.interactableModified)
                interactable?.interactionDistance.SetValue(-1f);

            this.interactableModified.Clear();
            this.interactableModified = null;
        }
    }
}
