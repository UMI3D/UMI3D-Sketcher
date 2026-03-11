using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Properties
{
    public abstract class AbstractSetObjectPropertyNode<T> : AbstractNodeController
    {
        protected AbstractSetObjectPropertyNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.umi3dNodeName, typeof(UMI3DNode))
                    .Tooltip("Object to modify")
                    .Build(),
                CreateValueInAnchor("Value", typeof(T))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Tooltip(GetPropertyTooltip())
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if ((!UMI3DCollaborationServer.Instance?.isRunning ?? true) || this.GraphController?.Context is null)
                return;

            try
            {
                var transaction = new Transaction { reliable = true };

                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value);
                UMI3DNode node = GraphObjectConverter.TryConvert<UMI3DNode>(this.Inputs[1].Value);

                if (node is not null)
                    transaction.AddIfNotNull(ModifyProperty(node, users, GraphObjectConverter.TryConvert<T>(this.Inputs[2].Value)));

                transaction.Dispatch();
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(GetType().Name + " Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }

        protected abstract IEnumerable<Operation> ModifyProperty(UMI3DNode node, IEnumerable<UMI3DUser> users, T value);

        protected abstract string GetPropertyTooltip();
    }
}
