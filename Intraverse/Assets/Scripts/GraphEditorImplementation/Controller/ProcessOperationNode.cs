using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Event
{
    [NodeLabel("Event/Operation")]
    public class ProcessOperationNode : AbstractNodeController
    {
        #region Fields

        private bool Active { get; set; }

        private ProcessOperationEvent CurrentOperation => GraphObjectConverter.TryConvert<ProcessOperationEvent>(this.Inputs[2].Value);

        private bool DisplayGuide => GraphObjectConverter.TryConvert<bool>(this.Inputs[3].Value);

        private GraphAnchor triggerOutAnchor, completedOutAnchor, errorOutAnchor;

        #endregion

        #region Methods

        public ProcessOperationNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Listen to an environment operation (only works when server runs).\nCan be used to design process.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Active")
                    .OnTrigger((_,_) => SetActive(true))
                    .Tooltip("Define that this operation is expected in the process")
                    .Build(),
                CreateTriggerInAnchor("Reset")
                    .OnTrigger((_,_) => SetActive(false))
                    .Tooltip("Define that this operation is not expected in the process at this moment")
                    .Build(),
                CreateValueInAnchor("Operation",typeof(ProcessOperationEvent))
                    .ValueInteractable()
                    .OnTrigger(SetOperation)
                    .Build(),
                CreateValueInAnchor("Display Guide",typeof(bool))
                    .ValueInteractable()
                    .Tooltip("If true, a helper will be display to guide users when this operation is expected")
                    .OnTrigger(SetGuide)
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                .Tooltip("Default output triggered after activating or resetting this node")
                    .Build(out this.triggerOutAnchor),
                CreateTriggerOutAnchor("Completed")
                    .Tooltip("Trigger when associated operation is done and expected")
                    .Build(out this.completedOutAnchor),
                CreateTriggerOutAnchor("Error")
                    .Tooltip("Trigger when associated operation is done and not expected")
                    .Build(out this.errorOutAnchor)
            };
        }

        public override void OnDelete()
        {
            if (this.CurrentOperation != null)
                this.CurrentOperation.OnInvoke -= OnOperationDone;
        }

        private void SetOperation(GraphAnchor anchor, object value)
        {
            ProcessOperationEvent op = GraphObjectConverter.TryConvert<ProcessOperationEvent>(value);

            if (op is null)
            {
                if (this.CurrentOperation is not null)
                    this.CurrentOperation.OnInvoke -= OnOperationDone;

                anchor.Value = null;
                return;
            }

            if (this.CurrentOperation is not null)
                this.CurrentOperation.OnInvoke -= OnOperationDone;

            op.OnInvoke += OnOperationDone;

            anchor.Value = op;
        }

        private void OnOperationDone(List<object> parameters)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning || this.GraphController.Context is null)
                return;

            if (this.Active)
            {
                SetActive(false);
                this.completedOutAnchor.TriggerObservers();
            }
            else
                this.errorOutAnchor.TriggerObservers();
        }

        private void SetActive(bool active)
        {
            if (this.GraphController.Context is null)
                return;

            this.Active = active;

            if (this.CurrentOperation?.Helper is not null && this.DisplayGuide)
            {
                Transaction t = TransactionHelper.Create(true);

                if (this.Active)
                    t.AddIfNotNull(this.CurrentOperation?.Helper.DisplayHelper());
                else
                    t.AddIfNotNull(this.CurrentOperation?.Helper.HideHelper());

                t.Dispatch();
            }

            this.triggerOutAnchor.TriggerObservers();
        }

        private void SetGuide(GraphAnchor anchor, object value)
        {
            bool displayGuide = GraphObjectConverter.TryConvert<bool>(value);
            anchor.Value = displayGuide;

            if (this.GraphController.Context is null)
                return;

            Transaction t = TransactionHelper.Create(true);

            if (this.Active && displayGuide)
            {
                t.AddIfNotNull(this.CurrentOperation?.Helper.DisplayHelper());
            }
            else
            {
                t.AddIfNotNull(this.CurrentOperation?.Helper.HideHelper());
            }

            t.Dispatch();
        }

        #endregion
    }
}