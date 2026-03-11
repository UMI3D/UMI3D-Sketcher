using Intraverse.GraphEditor.Common.Model;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Create String Interaction")]
    public class CreateStringInteractionNode : AbstractCreateParameterInteractionNode<string>
    {
        private GraphAnchor isPrivateInAnchor, multilineInAnchor, nbLineInAnchor;

        public CreateStringInteractionNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalInputs.Add(CreateValueInAnchor("Private", typeof(bool))
                .DefaultValue(false)
                .Tooltip("If true this parameter should be display as a password.\nDon't update at runtime.")
                .ValueInteractable()
                .Build(out this.isPrivateInAnchor));

            this.InternalInputs.Add(CreateValueInAnchor("Multiline", typeof(bool))
                .DefaultValue(false)
                .Tooltip("Don't update at runtime.")
                .ValueInteractable()
                .Build(out this.multilineInAnchor));

            this.InternalInputs.Add(CreateValueInAnchor("Number of lines", typeof(int))
                .DefaultValue(0)
                .Tooltip("If multiline is check, defines the number of line to display.\nDon't update at runtime.")
                .ValueInteractable()
                .Build(out this.nbLineInAnchor));
        }

        protected override string GetSpecificTooltip() => "Enable a user to enter a text";

        protected override AbstractInteraction CreateAndRegisterInteraction(GameObject go, GraphAnchor triggerOutAnchor, GraphAnchor valueOutAnchor, GraphAnchor userOutAnchor)
        {
            StringParameter parameter = go.AddComponent<StringParameter>();
            parameter.isPrivate = this.isPrivateInAnchor.TryConvertValue<bool>();
            parameter.isMultiline = this.multilineInAnchor.TryConvertValue<bool>();
            parameter.nbLine = Mathf.Clamp(this.nbLineInAnchor.TryConvertValue<int>(), 0, 10);
            parameter.onChange.AddListener(ev =>
            {
                valueOutAnchor.Value = ev.value;
                userOutAnchor.Value = ev.user;

                triggerOutAnchor.TriggerObservers();
            });

            return parameter;
        }
    }
}

