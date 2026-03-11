using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using umi3d.edk;
using umi3d.edk.interaction;
using static umi3d.edk.interaction.UMI3DInteractable;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties
{
    /// <summary>
    /// Node adding triggers on an object hovering.
    /// </summary>
    [NodeLabel("Object/Interaction/Listen to Hover")]
    public class ListenToHoverNode : AbstractNodeController
    {
        /// <summary>
        /// True if this node required to add an this.interactable on the object.
        /// </summary>
        private bool hasCreatedInteractable;

        /// <summary>
        /// Asset being watched for user's hovering.
        /// </summary>
        private AbstractAsset asset;

        private bool isListening;
        private UMI3DInteractable interactable;

        #region DI

        private readonly IDreamtimeLogger consoleLogger;
        private readonly IUMI3DServer umi3dServer;

        public ListenToHoverNode(IGraphController controller, IDreamtimeLogger consoleLogger, IUMI3DServer umi3dServer) : base(controller)
        {
            this.consoleLogger = consoleLogger;
            this.umi3dServer = umi3dServer;
        }

        public ListenToHoverNode(IGraphController controller) : this(controller, new ConsoleLogger(), UMI3DServer.Instance)
        {
        }

        #endregion DI

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Listen hovering of a " + GraphEditorName.abstractAssetName;
            this.Node.Color = GraphEditorColor.interactionColor;
        }

        #region Strings

        public const string START_LISTENING_TRIGGER_ANCHOR_LABEL = "Start listening";
        public const string START_LISTENING_TRIGGER_ANCHOR_TOOLTIP = "Trigger to start listening hover on the object.";

        public const string STOP_LISTENING_TRIGGER_ANCHOR_LABEL = "Stop listening";
        public const string STOP_LISTENING_TRIGGER_ANCHOR_TOOLTIP = "Trigger to start listening hover on the object.";

        public const string OBJECT_LISTENED_ANCHOR_LABEL = GraphEditorName.abstractAssetName;
        public const string OBJECT_LISTENED_ANCHOR_TOOLTIP = "Object to listen hovering from";

        public const string ON_HOVER_ENTER_TRIGGER_OUT_ANCHOR_LABEL = "On Hover Enter";
        public const string ON_HOVER_ENTER_TRIGGER_OUT_ANCHOR_TOOLTIP = "Triggered when a user starts to hover the object.";

        public const string ON_HOVER_EXIT_TRIGGER_OUT_ANCHOR_LABEL = "On Hover Exit";
        public const string ON_HOVER_EXIT_TRIGGER_OUT_ANCHOR_TOOLTIP = "Triggered when a user stops to hover the object.";

        public const string USER_OUT_ANCHOR_LABEL = "Hovering User";
        public const string USER_OUT_ANCHOR_TOOLTIP = "User that has performed the hover action.";

        #endregion Strings

        private GraphAnchor startListeningTriggerInput;
        private GraphAnchor stopListeningTriggerInput;
        private GraphAnchor objectInput;

        private GraphAnchor triggerOutput;
        private GraphAnchor onHoverEnterTriggerOutput;
        private GraphAnchor onHoverExitTriggerOutput;
        private GraphAnchor userOutput;

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor(START_LISTENING_TRIGGER_ANCHOR_LABEL)
                    .Tooltip(START_LISTENING_TRIGGER_ANCHOR_TOOLTIP)
                    .OnTrigger((_, _) => this.StartListening())
                    .Build(),
                CreateTriggerInAnchor(STOP_LISTENING_TRIGGER_ANCHOR_LABEL)
                    .Tooltip(STOP_LISTENING_TRIGGER_ANCHOR_TOOLTIP)
                    .OnTrigger((_, _) => this.StopListening())
                    .Build(),
                CreateValueInAnchor(OBJECT_LISTENED_ANCHOR_LABEL, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Tooltip(OBJECT_LISTENED_ANCHOR_TOOLTIP)
                    .Build()
            };

            int inputIndexer = 0;
            this.startListeningTriggerInput = this.InternalInputs[inputIndexer++];
            this.stopListeningTriggerInput = this.InternalInputs[inputIndexer++];
            this.objectInput = this.InternalInputs[inputIndexer++];

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Triggered only after starting listening.")
                    .Build(),
                CreateTriggerOutAnchor(ON_HOVER_ENTER_TRIGGER_OUT_ANCHOR_LABEL)
                    .Tooltip(ON_HOVER_ENTER_TRIGGER_OUT_ANCHOR_TOOLTIP)
                    .Build(),
                CreateTriggerOutAnchor(ON_HOVER_EXIT_TRIGGER_OUT_ANCHOR_LABEL)
                    .Tooltip(ON_HOVER_EXIT_TRIGGER_OUT_ANCHOR_TOOLTIP)
                    .Build(),
                CreateValueOutAnchor(USER_OUT_ANCHOR_LABEL, typeof(UMI3DUser))
                    .Tooltip(USER_OUT_ANCHOR_TOOLTIP)
                    .Build()
            };

            int outputIndexer = 0;
            this.triggerOutput = this.InternalOutputs[outputIndexer++];
            this.onHoverEnterTriggerOutput = this.InternalOutputs[outputIndexer++];
            this.onHoverExitTriggerOutput = this.InternalOutputs[outputIndexer++];
            this.userOutput = this.InternalOutputs[outputIndexer++];
        }

        private void StartListening()
        {
            if (this.GraphController.Context is null)
                return;

            this.asset = GraphObjectConverter.TryConvert<AbstractAsset>(this.objectInput.Value);

            if (this.asset == null)
            {
                this.consoleLogger.Log("Input not defined. Skipped node.", LOG_SEVERITY.Medium);
                return;
            }

            this.interactable = this.asset.DeclareInteraction(this, true, out Operation createInteractableOperation);

            if (createInteractableOperation != null)
            {
                this.hasCreatedInteractable = true;

                Transaction transaction = new(true);
                transaction.AddIfNotNull(createInteractableOperation);
                this.umi3dServer.DispatchTransaction(transaction);
            }

            this.interactable.onHoverEnter.AddListener(OnHoverEnter);
            this.interactable.onHoverExit.AddListener(OnHoverExit);

            this.triggerOutput.TriggerObservers();

            this.isListening = true;
        }

        private void StopListening()
        {
            if (this.GraphController.Context is null)
                return;

            if (!this.isListening)
                return;

            this.asset = GraphObjectConverter.TryConvert<AbstractAsset>(this.objectInput.Value);

            if (this.asset == null)
            {
                this.consoleLogger.Log("Input not defined. Skipped node.", LOG_SEVERITY.Medium);
                return;
            }

            this.interactable.onHoverEnter.RemoveListener(OnHoverEnter);
            this.interactable.onHoverExit.RemoveListener(OnHoverExit);

            this.isListening = false;
        }

        private void OnHoverEnter(HoverEventContent hoverContent)
        {
            this.userOutput.Value = hoverContent.user;
            this.onHoverEnterTriggerOutput.TriggerObservers();
        }

        private void OnHoverExit(HoverEventContent hoverContent)
        {
            this.userOutput.Value = hoverContent.user;
            this.onHoverExitTriggerOutput.TriggerObservers();
        }

        public override void OnDelete()
        {
            if (!this.hasCreatedInteractable)
                return;

            if (this.asset == null)
                return;

            if (this.interactable == null)
                return;

            if (this.isListening)
            {
                this.interactable.onHoverEnter.RemoveListener(OnHoverEnter);
                this.interactable.onHoverExit.RemoveListener(OnHoverExit);
            }

            _ = this.asset.DeclareInteraction(this, false, out Operation deleteInteractableOperation);

            Transaction t = new(true);
            t.AddIfNotNull(deleteInteractableOperation);
            this.umi3dServer.DispatchTransaction(t);
        }
    }
}