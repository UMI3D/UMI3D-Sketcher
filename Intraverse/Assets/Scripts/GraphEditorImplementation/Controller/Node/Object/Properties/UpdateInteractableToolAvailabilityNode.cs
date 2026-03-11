using DigitalTwinMaker;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.interaction;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties
{
    /// <summary>
    /// Node that change the availability of an interactable.
    /// </summary>
    [NodeLabel("Object/Interaction/Update Interactable Tool Availability")]
    public class UpdateInteractableToolAvailabilityNode : AbstractNodeController
    {
        public UpdateInteractableToolAvailabilityNode(IGraphController controller, IIntraverseLogger consoleLogger, IUMI3DServer umi3dServer) : base(controller)
        {
            this.consoleLogger = consoleLogger;
            this.umi3dServer = umi3dServer;
        }

        public UpdateInteractableToolAvailabilityNode(IGraphController controller) : this(controller, new ConsoleLogger(), UMI3DServer.Instance)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.interactionColor;
            this.Node.Tooltip = "Change the availability of an interaction container in an " + GraphEditorName.abstractAssetName;
        }

        private readonly IUMI3DServer umi3dServer;
        private readonly IIntraverseLogger consoleLogger;

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger((_, _) => UpdateInteractableActivation())
                    .Build(),
                CreateValueInAnchor("Interactable tool", typeof(AbstractTool))
                    .Tooltip("Interaction container to enable/disable")
                    .Build(),
                CreateValueInAnchor("Should be available", typeof(bool))
                    .ValueInteractable()
                    .Tooltip("Should the interaction be available ?")
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void UpdateInteractableActivation()
        {
            int inputIndexer = 1;

            AbstractTool interactable = GraphObjectConverter.TryConvert<AbstractTool>(this.Inputs[inputIndexer++].Value);
            bool shouldBeActive = GraphObjectConverter.TryConvert<bool>(this.Inputs[inputIndexer++].Value);
            IEnumerable<UMI3DUser> affectedUsers = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[inputIndexer++].Value);

            if (interactable == null)
            {
                SkipNode("Invalid value. Interactable is null.");
                return;
            }

            if (affectedUsers != null && affectedUsers.Count() == 0)
            {
                SkipNode("User list not null but empty.");
                return;
            }

            Transaction t = new(true);

            if (affectedUsers == null)
            {
                t.AddIfNotNull(interactable.objectActive.SetValue(shouldBeActive));
                t.AddIfNotNull(interactable.objectActive.Sync());
            }
            else
            {
                foreach (UMI3DUser user in affectedUsers)
                {
                    t.AddIfNotNull(interactable.objectActive.SetValue(user, shouldBeActive));
                }
            }

            this.umi3dServer.DispatchTransaction(t);
            this.Outputs[0].TriggerObservers();
        }

        private string GenericErrorMessage => $"Graph Error: Graph {this.GraphController.Graph.Name} node {this.Node.Name}\n";
        private string NodeSkippedMessage => $"Node skipped. No pose condition created.";

        private void SkipNode(string errorMessage)
        {
            this.consoleLogger.Log(this.GenericErrorMessage + errorMessage + "\n" + this.NodeSkippedMessage, LOG_SEVERITY.Medium);
            this.Outputs[0].TriggerObservers();
        }
    }
}