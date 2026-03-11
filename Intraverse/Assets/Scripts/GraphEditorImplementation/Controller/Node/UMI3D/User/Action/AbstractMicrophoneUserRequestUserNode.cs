using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    public abstract class AbstractMicrophoneUserRequestUserNode : AbstractUMI3DNodeController
    {
        public AbstractMicrophoneUserRequestUserNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = $"{Tooltip()}\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected abstract string Tooltip();

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
            };
        }

        protected abstract bool GetStatus();

        protected abstract IEnumerable<UMI3DUser> GetUsers();

        private void OnTrigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context == null)
                return;

            try
            {
                IEnumerable<UMI3DUser> users = GetUsers();

                if (users is not null)
                {
                    MicrophoneStateRequest tp = new(this.GetStatus())
                    {
                        users = new HashSet<UMI3DUser>(users)
                    };

                    this.TransactionDispatcher.AddIfNotNull(tp, true);
                }
            }
            catch (System.Exception ex)
            {
                this.GraphController.Logger.LogError(nameof(MicrophoneStateRequest) + " Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}
