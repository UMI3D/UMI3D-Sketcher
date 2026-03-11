using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Properties
{
    public abstract class AbstractSetObjectPropertyNode<T> : AbstractUMI3DNodeController
    {
        private GraphAnchor objectInAnchor, valueInAnchor, usersInAnchor;

        private GraphAnchor triggerOutInAnchor;

        protected AbstractSetObjectPropertyNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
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
                    .Build(out this.objectInAnchor),
                CreateValueInAnchor("Value", typeof(T))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Tooltip(GetPropertyTooltip())
                    .Build(out this.valueInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(out this.triggerOutInAnchor),
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            try
            {
                IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();
                UMI3DNode node = this.objectInAnchor.TryConvertValue<UMI3DNode>();

                if (node != null)
                {
                    this.TransactionDispatcher.AddIfNotNull(ModifyProperty(node, users, this.valueInAnchor.TryConvertValue<T>()), true);
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(GetType().Name + " Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.triggerOutInAnchor.TriggerObservers();
        }

        protected abstract IEnumerable<Operation> ModifyProperty(UMI3DNode node, IEnumerable<UMI3DUser> users, T value);

        protected abstract string GetPropertyTooltip();
    }
}
