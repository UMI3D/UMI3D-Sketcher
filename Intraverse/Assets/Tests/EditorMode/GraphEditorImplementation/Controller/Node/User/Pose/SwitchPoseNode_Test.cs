using DigitalTwinMaker;
using Dreamtime.Pose;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture.description;
using umi3d.edk;
using umi3d.edk.userCapture.pose;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Pose
{
    [TestFixture, TestOf(typeof(SwitchPoseNode))]
    public class SwitchPoseNode_Test
    {
        private SwitchPoseNode switchPoseNode;

        private Mock<IGraphController> graphControllerMock;
        private Mock<IGraphEditorController> editorControllerMock;
        private Mock<IIntraverseLogger> loggerMock;
        private Mock<IUMI3DServer> umi3dServerMock;

        private GraphAnchor triggerInput;
        private GraphAnchor poseToPlayInput;
        private GraphAnchor poseToStopInput;
        private GraphAnchor usersInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        #region Setup

        [SetUp]
        public void SetUp()
        {
            this.graphControllerMock = new();
            this.graphControllerMock.Setup(x => x.Graph).Returns(new Graph());
            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            this.umi3dServerMock = new();
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(new HashSet<UMI3DUser>() { new() });

            this.loggerMock = new();

            this.editorControllerMock = new();

            this.switchPoseNode = new SwitchPoseNode(this.graphControllerMock.Object, this.loggerMock.Object, this.umi3dServerMock.Object);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            this.triggerInput = this.switchPoseNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            this.poseToStopInput = this.switchPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Pose to stop");
            this.poseToPlayInput = this.switchPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Pose to play");

            this.usersInput = this.switchPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Users");

            this.triggerOutput = this.switchPoseNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            this.triggerOutput.SetEditorController(this.editorControllerMock.Object);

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
        /// Given an unstarted server, 
        /// when triggered, 
        /// the node should not do anything.
        /// </summary>
        [Test]
        public void OnTrigger_ServerNotStarted()
        {
            // GIVEN
            this.graphControllerMock.Setup(x => x.Context).Returns(null);

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given both undefined pose, 
        /// When triggered, 
        /// Then the node should not do anything except triggers observers and log a message.
        /// </summary>
        [Test]
        public void OnTrigger_NullPoses()
        {
            // GIVEN
            PoseAnimation poseToStopAnimation = null;
            this.poseToStopInput.Value = poseToStopAnimation;

            PoseAnimation poseToPlayAnimation = null;
            this.poseToPlayInput.Value = poseToPlayAnimation;

            IEnumerable<UMI3DUser> users = null;
            this.usersInput.Value = users;

            this.loggerMock.Setup(x => x.LogError(It.IsAny<string>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.LogError(It.IsAny<string>(), false), Times.Once);
        }

        /// <summary>
        /// Given an undefined pose to stop and a valid pose to play, 
        /// When triggered, 
        /// Then the node should not do anything except triggers observers and log a message.
        /// </summary>
        [Test]
        public void OnTrigger_NullPoseToStop()
        {
            // GIVEN
            PoseAnimation poseToStopAnimation = null;
            this.poseToStopInput.Value = poseToStopAnimation;

            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            PoseAnimation poseToPlayAnimation = new(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.poseToPlayInput.Value = poseToPlayAnimation;

            IEnumerable<UMI3DUser> users = null;
            this.usersInput.Value = users;

            this.loggerMock.Setup(x => x.LogWarning(It.IsAny<string>(), false)).Verifiable();

            HashSet<UMI3DUser> allUsersOnServer = new() { new(), new() };
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.LogWarning(It.IsAny<string>(), false), Times.Once);
            this.umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<PlayPoseClipRequest>(op => !op.shouldStopPose && op.poseId == poseToPlayAnimation.poseClip.Id()))),
                                                Times.Once);
        }

        /// <summary>
        /// Given an undefined pose to play and a valid pose to stop, 
        /// When triggered, 
        /// Then the node should not do anything except triggers observers and log a message.
        /// </summary>
        [Test]
        public void OnTrigger_NullPoseToPlay()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            PoseAnimation poseToStopAnimation = new(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.poseToStopInput.Value = poseToStopAnimation;

            PoseAnimation poseToPlayAnimation = null;
            this.poseToPlayInput.Value = poseToPlayAnimation;

            IEnumerable<UMI3DUser> users = null;
            this.usersInput.Value = users;

            this.loggerMock.Setup(x => x.LogWarning(It.IsAny<string>(), false)).Verifiable();

            HashSet<UMI3DUser> allUsersOnServer = new() { new(), new() };
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.LogWarning(It.IsAny<string>(), false), Times.Once);
            this.umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<PlayPoseClipRequest>(op => op.shouldStopPose && op.poseId == poseToStopAnimation.poseClip.Id()))),
                                                            Times.Once);
        }

        /// <summary>
        /// Given valid inputs, 
        /// When triggered, 
        /// Then the node should stop the pose a on the user, play another pose then triggers the observers.
        /// </summary>
        [Test]
        public void OnTrigger()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            PoseAnimation poseToStopAnimation = new(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.poseToStopInput.Value = poseToStopAnimation;

            Mock<PoseResource> mockPoseResource2 = new(new PoseDto(), "MockPose2");
            PoseAnimation poseToPlayAnimation = new(mockPoseResource2.Object, new PoseClip(mockPoseResource2.Object), null);
            this.poseToPlayInput.Value = poseToPlayAnimation;

            IEnumerable<UMI3DUser> users = null;
            this.usersInput.Value = users;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            HashSet<UMI3DUser> allUsersOnServer = new() { new(), new() };
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);

            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
            this.umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<PlayPoseClipRequest>(op => op.shouldStopPose && op.poseId == poseToStopAnimation.poseClip.Id())
                                                                                                       && t.ContainsOperation<PlayPoseClipRequest>(op => !op.shouldStopPose && op.poseId == poseToPlayAnimation.poseClip.Id()))),
                                                                        Times.Once);
        }

        #endregion OnTrigger
    }
}