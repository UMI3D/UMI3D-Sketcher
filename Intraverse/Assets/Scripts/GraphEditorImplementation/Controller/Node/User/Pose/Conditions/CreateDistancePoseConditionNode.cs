using DigitalTwinMaker;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.userCapture.pose;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that create a pose condition validated when a one of the user is close enough to a node.
    /// </summary>
    [NodeLabel("User/Pose/Conditions/Create Distance Pose Condition")]
    public class CreateDistancePoseConditionNode : AbstractNodeController
    {
        public CreateDistancePoseConditionNode(IGraphController controller) : this(controller, new ConsoleLogger())
        {
        }

        public CreateDistancePoseConditionNode(IGraphController controller, IIntraverseLogger logger) : base(controller)
        {
            this.consoleLogger = logger;
        }

        private readonly IIntraverseLogger consoleLogger;

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Create a pose condition validated when a one of the user is close enough to a 3D object";
        }

        #region Anchors

        // # inputs
        public const string OBJECT_3D_ANCHOR_LABEL = GraphEditorName.umi3dNodeName;
        public const string OBJECT_3D_ANCHOR_TOOLTIP = "Object from which the distance will be calculated.";
        private GraphAnchor object3DInput;

        public const string BONE_ANCHOR_LABEL = "Bone";
        public const string BONE_ANCHOR_TOOLTIP = "Bone that should be close enough to the node.";
        private GraphAnchor boneInput;

        public const string DISTANCE_ANCHOR_LABEL = "Distance max";
        public const string DISTANCE_ANCHOR_TOOLTIP = "Distance threshold under which the condition is validated.";
        private GraphAnchor distanceInput;

        public const string USE_XZ_DISTANCE_ANCHOR_LABEL = "Use XZ distance";
        public const string USE_XZ_DISTANCE_ANCHOR_TOOLTIP = "If true, the distance is computed on the XZ plane instead of the XYZ 3D-space.\n" +
                                                              "Use this if you want to detect proximity in the way of a cylinder zone.";
        private GraphAnchor useXZDistanceInput;

        // # outputs
        private GraphAnchor triggerOutput;

        public const string POSE_CONDITION_OUT_ANCHOR_LABEL = "Pose condition";
        public const string POSE_CONDITION_OUT_ANCHOR_TOOLTIP = "Condition that should be validated to apply a pose.";
        private GraphAnchor constraintOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger((_, _) => CreateMagnitudePoseCondition())
                    .Build(),

                CreateValueInAnchor(OBJECT_3D_ANCHOR_LABEL, typeof(UMI3DNode))
                    .Tooltip(OBJECT_3D_ANCHOR_TOOLTIP)
                    .Build(out this.object3DInput),

                CreateValueInAnchor(BONE_ANCHOR_LABEL, typeof(uint))
                    .Tooltip(BONE_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(BoneType.Hips)
                    .Build(out this.boneInput),

                CreateValueInAnchor(DISTANCE_ANCHOR_LABEL, typeof(float))
                    .Tooltip(DISTANCE_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(1)
                    .Build(out this.distanceInput),

                CreateValueInAnchor(USE_XZ_DISTANCE_ANCHOR_LABEL, typeof(bool))
                    .Tooltip(USE_XZ_DISTANCE_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(out this.useXZDistanceInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                  CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutput),

                  CreateValueOutAnchor("Pose condition", typeof(IPoseAnimatorActivationCondition))
                    .Tooltip("Condition that should be validated to apply a pose.")
                    .Build(out this.constraintOutput),
            };
        }

        #endregion Anchors

        private void CreateMagnitudePoseCondition()
        {
            UMI3DNode umi3dNode = GraphObjectConverter.TryConvert<UMI3DNode>(this.object3DInput.Value);
            uint boneType = GraphObjectConverter.TryConvert<uint>(this.boneInput.Value);
            float maxDistance = GraphObjectConverter.TryConvert<float>(this.distanceInput.Value);
            bool useCylindricDistance = GraphObjectConverter.TryConvert<bool>(this.useXZDistanceInput.Value);

            if (umi3dNode == null)
            {
                SkipNode("Invalid input. Node is null.");
                return;
            }

            if (boneType is BoneType.None)
            {
                SkipNode("Invalid input. Bone type could not be of type None.");
                return;
            }

            if (maxDistance <= 0)
            {
                SkipNode("Invalid input. Distance should be strictly positive.");
                return;
            }

            MagnitudeCondition poseCondition = new()
            {
                RelativeNode = umi3dNode,
                Bone = boneType,
                Distance = maxDistance,
                IgnoreHeight = useCylindricDistance
            };

            this.constraintOutput.Value = poseCondition;
            this.triggerOutput.TriggerObservers();
        }

        private string GenericErrorMessage => $"Graph Error: Graph {this.GraphController.Graph.Name} node {this.Node.Name}\n";
        private string NodeSkippedMessage => $"Node skipped. No pose condition created.";

        private void SkipNode(string errorMessage)
        {
            this.consoleLogger.Log(this.GenericErrorMessage + errorMessage + "\n" + this.NodeSkippedMessage, LOG_SEVERITY.Medium);
            this.constraintOutput.Value = null;
            this.triggerOutput.TriggerObservers();
        }
    }
}