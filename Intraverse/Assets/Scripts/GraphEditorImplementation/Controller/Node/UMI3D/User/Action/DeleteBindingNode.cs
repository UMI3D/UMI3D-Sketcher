using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk.binding;
using umi3d.edk.collaboration;
using umi3d.edk.userCapture.binding;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Delete Binding")]
    public class DeleteBindingNode : AbstractUMI3DNodeController
    {
        public DeleteBindingNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Unbind a 3D Object bound to user(s).";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),

                CreateValueInAnchor("Binding", typeof(IEnumerable<BoneBinding>))
                    .ValueInteractable()
                    .Tooltip("Bindings to remove")
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
            };
        }

        private void OnTrigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context == null)
                return;

            IEnumerable<BoneBinding> bindings = GraphObjectConverter.TryConvert<IEnumerable<BoneBinding>>(this.Inputs[1].Value);

            try
            {
                if (bindings is not null)
                {
                    if (bindings.Count() == 1)
                    {
                        this.TransactionDispatcher.AddIfNotNull(BindingManager.Instance.RemoveBinding(bindings.First()), true);
                    }
                    else
                    {
                        foreach (BoneBinding binding in bindings)
                        {
                            this.TransactionDispatcher.AddIfNotNull(BindingManager.Instance.RemoveBinding(binding, UMI3DCollaborationServer.Collaboration.GetUser(binding.userId)), true);
                        }
                    }
                }
                else
                {
                    this.GraphController.Logger.LogError($"{nameof(DeleteBindingNode)} : null bindings given to the node");
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(DeleteBindingNode) + "Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}
