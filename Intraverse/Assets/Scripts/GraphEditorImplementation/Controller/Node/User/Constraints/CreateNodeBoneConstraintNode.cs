using DigitalTwinMaker;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using umi3d.edk;
using umi3d.edk.userCapture.tracking.constraint;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Constraints
{
    /// <summary>
    /// Node that allows to create a constraint to force a bone position and rotation for a skeleton.
    /// </summary>
    [NodeLabel("User/Bone constraint/Create Constraint")]
    public class CreateNodeBoneConstraintNode : AbstractNodeController
    {
        public CreateNodeBoneConstraintNode(IGraphController controller) : this(controller, new ConsoleLogger())
        {
        }

        public CreateNodeBoneConstraintNode(IGraphController controller, IIntraverseLogger logger) : base(controller)
        {
            this.consoleLogger = logger;
        }

        private readonly IIntraverseLogger consoleLogger;

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Create a constraint to force a user's bone to a position and rotation next to an object.";
        }

        #region Anchors

        // # inputs
        public const string BONE_CONSTRAINED_ANCHOR_LABEL = "Bone to constraint";
        public const string BONE_CONSTRAINED_ANCHOR_TOOLTIP = "User's skeleton bone that will be constrained.";
        private GraphAnchor boneConstrainedInput;

        public const string NODE_CONSTRAINING_ANCHOR_LABEL = "Constraining object";
        public const string NODE_CONSTRAINING_ANCHOR_TOOLTIP = "Node on which the bone will be attached.";
        private GraphAnchor boneConstrainingInput;

        public const string POSITION_OFFSET_ANCHOR_LABEL = "Position offset";
        public const string POSITION_OFFSET_ANCHOR_TOOLTIP = "Position offset of the bone relative to the node's one.";
        private GraphAnchor positionOffsetInput;

        public const string ROTATION_OFFSET_ANCHOR_LABEL = "Rotation offset";
        public const string ROTATION_OFFSET_ANCHOR_TOOLTIP = "Rotation offset of the bone relative to the node's one.\n" +
                                                             "Rotation is defined in Euler's angle in degrees.";

        private GraphAnchor rotationOffsetInput;

        // # outputs
        private GraphAnchor triggerOutput;

        public const string CONSTRAINT_OUT_ANCHOR_LABEL = "Bone constraint";
        public const string CONSTRAINT_OUT_ANCHOR_TOOLTIP = "Constraint that can force a user's bone to be at a specific place.";
        private GraphAnchor constraintOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger((_, _) => CreateNodeBoneConstraint())
                    .Build(),

                CreateValueInAnchor(BONE_CONSTRAINED_ANCHOR_LABEL, typeof(uint))
                    .DefaultValue(BoneType.Hips)
                    .Tooltip(BONE_CONSTRAINED_ANCHOR_TOOLTIP)
                    .Build(out this.boneConstrainedInput),

                CreateValueInAnchor(NODE_CONSTRAINING_ANCHOR_LABEL, typeof(UMI3DNode))
                    .ValueInteractable()
                    .Tooltip(NODE_CONSTRAINING_ANCHOR_TOOLTIP)
                    .Build(out this.boneConstrainingInput),

                CreateValueInAnchor(POSITION_OFFSET_ANCHOR_LABEL, typeof(Vector3))
                    .DefaultValue(Vector3.zero)
                    .ValueInteractable()
                    .Tooltip(POSITION_OFFSET_ANCHOR_TOOLTIP)
                    .Build(out this.positionOffsetInput),

                CreateValueInAnchor(ROTATION_OFFSET_ANCHOR_LABEL, typeof(Quaternion))
                    .DefaultValue(Quaternion.identity)
                    .ValueInteractable()
                    .Tooltip(ROTATION_OFFSET_ANCHOR_TOOLTIP)
                    .Build(out this.rotationOffsetInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutput),

                  CreateValueOutAnchor(CONSTRAINT_OUT_ANCHOR_LABEL, typeof(UMI3DNodeBoneConstraint))
                    .Tooltip(CONSTRAINT_OUT_ANCHOR_TOOLTIP)
                    .Build(out this.constraintOutput)
            };
        }

        #endregion Anchors

        private void CreateNodeBoneConstraint()
        {
            uint boneConstrained = GraphObjectConverter.TryConvert<uint>(this.boneConstrainedInput.Value);
            UMI3DNode nodeConstraining = GraphObjectConverter.TryConvert<UMI3DNode>(this.boneConstrainingInput.Value);
            Vector3 positionOffset = GraphObjectConverter.TryConvert<Vector3>(this.positionOffsetInput.Value);
            Quaternion rotationOffset = GraphObjectConverter.TryConvert<Quaternion>(this.rotationOffsetInput.Value);

            if (boneConstrained is BoneType.LastBone or BoneType.None)
            {
                SkipNode($"Invalid bone {BoneTypeHelper.GetBoneName(boneConstrained)} set to be constrained. Please set another bone as input.");
                return;
            }

            if (nodeConstraining == null)
            {
                SkipNode($"Contraining node is not defined. Please specify a constraining object as input.");
                return;
            }

            UMI3DNodeBoneConstraint nodeBoneConstraint = nodeConstraining.gameObject.AddComponent<UMI3DNodeBoneConstraint>();
            nodeBoneConstraint.Init();

            nodeBoneConstraint.ConstrainedBone.SetValue(boneConstrained);
            nodeBoneConstraint.ConstrainingNode.SetValue(nodeConstraining);
            nodeBoneConstraint.PositionOffset.SetValue(positionOffset);
            nodeBoneConstraint.RotationOffset.SetValue(rotationOffset);

            this.constraintOutput.Value = nodeBoneConstraint;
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