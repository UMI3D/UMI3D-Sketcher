using Dreamtime.Pose;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using umi3d.edk.userCapture.pose;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Pose
{
    [TestFixture, TestOf(typeof(GetPoseRootNode))]
    public class GetPoseRootNode_Test : AbstractIntraverseNodeTester
    {
        private GetPoseRootNode GetPoseRootNode;

        private GraphAnchor poseInput;

        private GraphAnchor boneOutput;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();
            this.GetPoseRootNode = new GetPoseRootNode(this.graphControllerMock.Object);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            this.poseInput = this.GetPoseRootNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == GetPoseRootNode.POSE_RESOURCE_ANCHOR_LABEL);

            this.boneOutput = this.GetPoseRootNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == GetPoseRootNode.ROOT_BONE_ANCHOR_ANCHOR_OUTPUT_LABEL);
        }

        #endregion Setup

        #region OnValueChanged

        /// <summary>
        /// Given a null pose as input, when the value is detected, the output is a None bone type.
        /// </summary>
        [Test]
        public void OnValueChanged_NullPose()
        {
            // GIVEN
            PoseAnimation poseAnimation = null;

            // WHEN
            TestDelegate action = () => this.poseInput.OnTrigger?.Invoke(this.poseInput, poseAnimation);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.AreEqual(BoneType.None, (uint)this.boneOutput.Value);
        }

        /// <summary>
        /// Given a pose with a null pose clip as input, when the value is detected, the output is a None bone type.
        /// </summary>
        [Test]
        public void OnValueChanged_NullPoseClip()
        {
            // GIVEN
            PoseAnimation poseAnimation = new(null, null, null);

            // WHEN
            TestDelegate action = () => this.poseInput.OnTrigger?.Invoke(this.poseInput, poseAnimation);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.AreEqual(BoneType.None, (uint)this.boneOutput.Value);
        }

        /// <summary>
        /// Given a pose with a null anchor as input, when the value is detected, the output is a None bone type.
        /// </summary>
        [Test]
        public void OnValueChanged_NullAnchor()
        {
            // GIVEN
            PoseAnimation poseAnimation = new(new(new() { anchor = null }, "pose"), null, null);

            // WHEN
            TestDelegate action = () => this.poseInput.OnTrigger?.Invoke(this.poseInput, poseAnimation);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.AreEqual(BoneType.None, (uint)this.boneOutput.Value);
        }

        /// <summary>
        /// Given a valid pose as input, when the value is detected, the output is the bone type at the anchor of the pose.
        /// </summary>
        [Test]
        public void OnValueChanged([Random(BoneType.None, BoneType.LastBone, 3)] uint anchorBoneType)
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto()
            {
                anchor = new() { bone = anchorBoneType }
            }, "MockPose");
            var poseAnimation = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.poseInput.Value = poseAnimation;

            // WHEN
            TestDelegate action = () => this.poseInput.OnTrigger?.Invoke(this.poseInput, poseAnimation);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.AreEqual(anchorBoneType, (uint)this.boneOutput.Value);
        }

        #endregion OnValueChanged
    }
}