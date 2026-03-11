using DigitalTwinMaker;
using Dreamtime.Pose;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System.Linq;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using umi3d.edk.userCapture.pose;
using umi3d.edk.userCapture.tracking.constraint;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Pose
{
    [TestFixture, TestOf(typeof(CreatePoseAnimatorNode))]
    public class CreatePoseAnimatorNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private CreatePoseAnimatorNode createPoseAnimatorNode;

        Mock<IUMI3DManagementService> umi3dServiceMock;

        private GraphAnchor triggerInput;
        private GraphAnchor poseInput;
        private GraphAnchor durationInput;
        private GraphAnchor poseConditionInput;
        private GraphAnchor boneConstraintInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            this.umi3dServiceMock = new();

            this.createPoseAnimatorNode = new CreatePoseAnimatorNode(this.graphControllerMock.Object, this.loggerMock.Object, this.umi3dServiceMock.Object);

            this.triggerInput = this.createPoseAnimatorNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            this.poseInput = this.createPoseAnimatorNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreatePoseAnimatorNode.POSE_RESOURCE_ANCHOR_LABEL);
            this.durationInput = this.createPoseAnimatorNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreatePoseAnimatorNode.DURATION_ANCHOR_LABEL);
            this.boneConstraintInput = this.createPoseAnimatorNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreatePoseAnimatorNode.BONE_ANCHORING_CONSTRAINT_ANCHOR_LABEL);
            this.poseConditionInput = this.createPoseAnimatorNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreatePoseAnimatorNode.POSE_CONDITION_ANCHOR_LABEL);

            this.triggerOutput = this.createPoseAnimatorNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");

            this.wasTriggerOutputCalled = false;
            GraphAnchor listeningGraphAnchor = new()
            {
                OnTrigger = (_, _) => this.wasTriggerOutputCalled = true
            };
            this.triggerOutput.Observers.Add(listeningGraphAnchor);
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given a null pose as input, when the node is trigged, nothing is done and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullPose()
        {
            // GIVEN
            PoseAnimation poseAnimation = null;
            this.poseInput.Value = poseAnimation;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a null pose as input, when the node is trigged, nothing is done and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullPoseClip()
        {
            // GIVEN
            PoseAnimation poseAnimation = new(null, null, null);
            this.poseInput.Value = poseAnimation;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a null pose conditions as input, 
        /// when the node is trigged, 
        /// then the pose animator is created with an empty list of conditions and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullPoseConditions()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto() { }, "MockPose");
            var poseAnimation = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.poseInput.Value = poseAnimation;

            ulong duration = 3;
            this.durationInput.Value = duration;

            GameObject fakeRootGo = new("Fake root");
            this.umi3dServiceMock.Setup(x => x.Umi3dRoot).Returns(fakeRootGo.transform);

            IPoseAnimatorActivationCondition poseCondition = null;
            this.poseConditionInput.Value = poseCondition;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);

            Transform root = fakeRootGo.transform.Find(CreatePoseAnimatorNode.POSE_ANIMATORS_ROOT_NAME);
            Assert.IsNotNull(root);

            UMI3DPoseAnimator poseAnimator = root.GetComponentInChildren<UMI3DPoseAnimator>();
            Assert.IsNotNull(poseAnimator);
            Assert.AreEqual(poseAnimation.poseResource, poseAnimator.Pose);
            Assert.AreEqual(poseAnimation.poseClip, poseAnimator.PoseClip.GetValue());
            Assert.AreEqual(duration, poseAnimator.PoseApplicationDuration.GetValue().duration);
            Assert.AreEqual(0, poseAnimator.ActivationConditions.GetValue().Count);

            // teardown
            UnityEngine.Object.DestroyImmediate(fakeRootGo);
        }

        /// <summary>
        /// Given va null bone constraint, 
        /// when the node is triggered, 
        /// then the pose animator is created with corresponding values and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullConstraint()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto() { }, "MockPose");
            var poseAnimation = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.poseInput.Value = poseAnimation;

            ulong duration = 3;
            this.durationInput.Value = duration;

            GameObject fakeRootGo = new("Fake root");
            this.umi3dServiceMock.Setup(x => x.Umi3dRoot).Returns(fakeRootGo.transform);

            Mock<IPoseAnimatorActivationCondition> poseConditionMock = new();
            IPoseAnimatorActivationCondition poseCondition = poseConditionMock.Object;
            this.poseConditionInput.Value = poseCondition;

            IBoneConstraint boneConstraint = null;
            this.boneConstraintInput.Value = boneConstraint;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);

            Transform root = fakeRootGo.transform.Find(CreatePoseAnimatorNode.POSE_ANIMATORS_ROOT_NAME);
            Assert.IsNotNull(root);

            UMI3DPoseAnimator poseAnimator = root.GetComponentInChildren<UMI3DPoseAnimator>();
            Assert.IsNotNull(poseAnimator);
            Assert.AreEqual(poseAnimation.poseResource, poseAnimator.Pose);
            Assert.AreEqual(poseAnimation.poseClip, poseAnimator.PoseClip.GetValue());
            Assert.AreEqual(duration, poseAnimator.PoseApplicationDuration.GetValue().duration);
            Assert.AreEqual(poseCondition, poseAnimator.ActivationConditions.GetValue(0));
            Assert.AreEqual(boneConstraint, poseAnimator.AnchoringConstraint.GetValue());

            // teardown
            UnityEngine.Object.DestroyImmediate(fakeRootGo);
        }

        /// <summary>
        /// Given valid inputs, when the node is triggered, the pose animator is created with corresponding values and output are called.
        /// </summary>
        [Test]
        public void OnTrigger()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto() { }, "MockPose");
            var poseAnimation = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.poseInput.Value = poseAnimation;

            ulong duration = 3;
            this.durationInput.Value = duration;

            GameObject fakeRootGo = new("Fake root");
            this.umi3dServiceMock.Setup(x => x.Umi3dRoot).Returns(fakeRootGo.transform);

            Mock<IPoseAnimatorActivationCondition> poseConditionMock = new();
            IPoseAnimatorActivationCondition poseCondition = poseConditionMock.Object;
            this.poseConditionInput.Value = poseCondition;

            Mock<IBoneConstraint> boneConstraintMock = new();
            IBoneConstraint boneConstraint = boneConstraintMock.Object;
            this.boneConstraintInput.Value = boneConstraint;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);

            Transform root = fakeRootGo.transform.Find(CreatePoseAnimatorNode.POSE_ANIMATORS_ROOT_NAME);
            Assert.IsNotNull(root);

            UMI3DPoseAnimator poseAnimator = root.GetComponentInChildren<UMI3DPoseAnimator>();
            Assert.IsNotNull(poseAnimator);
            Assert.AreEqual(poseAnimation.poseResource, poseAnimator.Pose);
            Assert.AreEqual(poseAnimation.poseClip, poseAnimator.PoseClip.GetValue());
            Assert.AreEqual(duration, poseAnimator.PoseApplicationDuration.GetValue().duration);
            Assert.AreEqual(poseCondition, poseAnimator.ActivationConditions.GetValue(0));
            Assert.AreEqual(boneConstraint, poseAnimator.AnchoringConstraint.GetValue());

            // teardown
            UnityEngine.Object.DestroyImmediate(fakeRootGo);
        }

        #endregion OnTrigger

    }
}
