using Intraverse.GraphEditor.Common.Model;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Create String Interaction")]
    public class CreateStringInteractionNode : AbstractCreateParameterInteractionNode<string>
    {
        public CreateStringInteractionNode(IGraphController controller) : base(controller)
        {
        }

        protected override string GetSpecificTooltip() => "Enable a user to enter a text";

        protected override AbstractInteraction CreateAndRegisterInteraction(GameObject go, GraphAnchor triggerOutAnchor, GraphAnchor valueOutAnchor, GraphAnchor userOutAnchor)
        {
            StringParameter parameter = go.AddComponent<StringParameter>();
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

