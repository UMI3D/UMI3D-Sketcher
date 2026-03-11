using DigitalTwinMaker;
using Dreamtime.Pose;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk.userCapture.tracking.constraint;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.pose;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that allows to force a pose application to a user.
    /// </summary>
    [NodeLabel("User/Pose/Create Pose Animator")]
    public class CreatePoseAnimatorNode : AbstractNodeController
    {
        public const string POSE_ANIMATORS_ROOT_NAME = "Pose Animators from graph root";

        private readonly IUMI3DManagementService umi3dService;
        private readonly IDreamtimeLogger consoleLogger;

        public CreatePoseAnimatorNode(IGraphController controller, IDreamtimeLogger consoleLogger, IUMI3DManagementService umi3dService) : base(controller)
        {
            this.consoleLogger = consoleLogger;
            this.umi3dService = umi3dService;
        }

        public CreatePoseAnimatorNode(IGraphController controller) : this(controller, new ConsoleLogger(), TwinPlayer.Instance)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Define a pose animator that plays a pose on users when its conditions are validated.";
        }

        #region Anchors

        // # inputs
        public const string POSE_RESOURCE_ANCHOR_LABEL = "Pose";
        public const string POSE_RESOURCE_ANCHOR_TOOLTIP = "Pose resource played by users' skeleton.";
        private GraphAnchor poseInput;

        public const string POSE_CONDITION_ANCHOR_LABEL = "Pose condition";
        public const string POSE_CONDITION_ANCHOR_TOOLTIP = "Conditions that should be validated to apply the pose.";
        private GraphAnchor poseConditionInput;

        public const string DURATION_ANCHOR_LABEL = "Duration";
        public const string DURATION_ANCHOR_TOOLTIP = "Duration of the pose playing.";
        private GraphAnchor durationInput;

        public const string BONE_ANCHORING_CONSTRAINT_ANCHOR_LABEL = "Bone anchoring constraint";
        public const string BONE_ANCHORING_CONSTRAINT_ANCHOR_TOOLTIP = "Constraint to apply when pose is played.";
        private GraphAnchor boneAnchoringConstraintInput;

        // # outputs
        private GraphAnchor triggerOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger((_, _) => CreatePoseAnimator())
                    .Build(),

                CreateValueInAnchor(POSE_RESOURCE_ANCHOR_LABEL, typeof(PoseAnimation))
                    .Tooltip(POSE_RESOURCE_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .Filter(GraphEditorFilter.poseResourceFilter)
                    .Build(out this.poseInput),

                CreateValueInAnchor(POSE_CONDITION_ANCHOR_LABEL, typeof(IPoseAnimatorActivationCondition))
                    .Tooltip(POSE_CONDITION_ANCHOR_TOOLTIP)
                    .Build(out this.poseConditionInput),

                CreateValueInAnchor(DURATION_ANCHOR_LABEL, typeof(float))
                    .Tooltip(DURATION_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(0)
                    .Build(out this.durationInput),

                CreateValueInAnchor(BONE_ANCHORING_CONSTRAINT_ANCHOR_LABEL, typeof(IBoneConstraint))
                    .Tooltip(BONE_ANCHORING_CONSTRAINT_ANCHOR_TOOLTIP)
                    .Build(out this.boneAnchoringConstraintInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                  CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutput)
            };
        }

        #endregion Anchors

        private UMI3DPoseAnimator poseAnimatorCreated;

        public override void OnDelete()
        {
            base.OnDelete();

            if (this.poseAnimatorCreated != null)
                DeletePoseAnimator();
        }

        private void DeletePoseAnimator()
        {
            UnityEngine.Object.Destroy(this.poseAnimatorCreated);

            // if no pose animator remains in scene, destroy the special node
            Transform umi3dRoot = this.umi3dService.Umi3dRoot;
            Transform poseAnimatorsFromGraphRoot = umi3dRoot.Find(POSE_ANIMATORS_ROOT_NAME);

            if (poseAnimatorsFromGraphRoot != null)
            {
                int nbOfPoseAnimatorRemaining = poseAnimatorsFromGraphRoot.gameObject.GetComponents<UMI3DPoseAnimator>().Length;
                if (nbOfPoseAnimatorRemaining == 0)
                {
                    UnityEngine.Object.Destroy(poseAnimatorsFromGraphRoot.gameObject);
                }
            }
        }

        private void CreatePoseAnimator()
        {
            PoseAnimation poseAnimation = GraphObjectConverter.TryConvert<PoseAnimation>(this.poseInput.Value);
            IPoseAnimatorActivationCondition poseCondition = GraphObjectConverter.TryConvert<IPoseAnimatorActivationCondition>(this.poseConditionInput.Value);
            ulong poseDuration = GraphObjectConverter.TryConvert<ulong>(this.durationInput.Value);
            IBoneConstraint boneConstraint = GraphObjectConverter.TryConvert<IBoneConstraint>(this.boneAnchoringConstraintInput.Value);

            if (poseAnimation == null)
            {
                SkipNode("Invalid input. Pose animation is not specified. Please add a pose animation as input to the dedicated graph anchor.");
                return;
            }

            if (poseAnimation.poseClip == null || poseAnimation.poseResource == null)
            {
                SkipNode("Invalid input. Specified pose animation is related to an inexistant pose resource. Please check the pose resource state.");
                return;
            }

            if (this.poseAnimatorCreated != null)
                DeletePoseAnimator();

            // create and setup pose animator
            GameObject poseAnimatorRoot = GetPoseAnimatorsRoot();
            UMI3DNode newNode = new GameObject($"Pose animator node. Graph {this.Node.GraphId}, ID: {this.Node.Id}.").AddComponent<UMI3DNode>();
            newNode.transform.SetParent(poseAnimatorRoot.transform);
            UMI3DPoseAnimator poseAnimator = newNode.gameObject.AddComponent<UMI3DPoseAnimator>();
            poseAnimator.Init();
            this.poseAnimatorCreated = poseAnimator; // cache to destroy when deleting node

            poseAnimator.Pose = poseAnimation.poseResource;
            poseAnimator.PoseClip.SetValue(poseAnimation.poseClip);

            if (poseCondition != null) // no warning here because having no pose condition is fine
                poseAnimator.ActivationConditions.Add(poseCondition);

            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO); // need that most of the time if distance condition are used, and in the logic of the node graph

            poseAnimator.PoseApplicationDuration.SetValue(new()
            {
                duration = poseDuration,
                hasMin = poseDuration > 0,
                hasMax = poseDuration > 0,
                min = poseDuration,
                max = poseDuration
            });

            poseAnimator.AnchoringConstraint.SetValue(boneConstraint);

            this.triggerOutput.TriggerObservers();
        }

        private GameObject GetPoseAnimatorsRoot()
        {
            Transform umi3dRoot = this.umi3dService.Umi3dRoot;
            Transform poseAnimatorsFromGraphRoot = umi3dRoot.Find(POSE_ANIMATORS_ROOT_NAME);

            if (poseAnimatorsFromGraphRoot == null)
            {
                GameObject poseAnimatorsFromGraphRootGo = new(POSE_ANIMATORS_ROOT_NAME);
                poseAnimatorsFromGraphRootGo.transform.SetParent(umi3dRoot);
                UMI3DNode node = poseAnimatorsFromGraphRootGo.AddComponent<UMI3DNode>();
                node.objectIsStatic.SetValue(true);
                poseAnimatorsFromGraphRoot = poseAnimatorsFromGraphRootGo.transform;
            }

            return poseAnimatorsFromGraphRoot.gameObject;
        }

        private string GenericErrorMessage => $"Graph Error: Graph {this.GraphController.Graph.Name} node {this.Node.Name}\n";
        private string NodeSkippedMessage => $"Node skipped. No pose condition created.";

        private void SkipNode(string errorMessage)
        {
            this.consoleLogger.Log(this.GenericErrorMessage + errorMessage + "\n" + this.NodeSkippedMessage, LOG_SEVERITY.Medium);
            this.triggerOutput.TriggerObservers();
        }
    }
}