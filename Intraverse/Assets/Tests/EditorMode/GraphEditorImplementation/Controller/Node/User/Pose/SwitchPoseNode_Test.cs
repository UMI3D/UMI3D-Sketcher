using DigitalTwinMaker;
using Dreamtime.Pose;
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
        private Mock<IDreamtimeLogger> loggerMock;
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
            graphControllerMock = new();
            graphControllerMock.Setup(x => x.Graph).Returns(new Graph());
            graphControllerMock.Setup(x => x.Context).Returns(true);


            umi3dServerMock = new();
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(new HashSet<UMI3DUser>() { new() });

            loggerMock = new();

            switchPoseNode = new SwitchPoseNode(graphControllerMock.Object, loggerMock.Object, umi3dServerMock.Object);

            graphControllerMock.Setup(x => x.Context).Returns(true);

            triggerInput = switchPoseNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            poseToStopInput = switchPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Pose to stop");
            poseToPlayInput = switchPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Pose to play");

            usersInput = switchPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Users");

            triggerOutput = switchPoseNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            wasTriggerOutputCalled = false;
            GraphAnchor listeningGraphAnchor = new GraphAnchor
            {
                OnTrigger = (_, _) => wasTriggerOutputCalled = true
            };
            triggerOutput.Observers.Add(listeningGraphAnchor);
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
            graphControllerMock.Setup(x => x.Context).Returns(null);

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(wasTriggerOutputCalled);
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
            poseToStopInput.Value = poseToStopAnimation;

            PoseAnimation poseToPlayAnimation = null;
            poseToPlayInput.Value = poseToPlayAnimation;

            IEnumerable<UMI3DUser> users = null;
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();


            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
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
            poseToStopInput.Value = poseToStopAnimation;

            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            PoseAnimation poseToPlayAnimation = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            poseToPlayInput.Value = poseToPlayAnimation;

            IEnumerable<UMI3DUser> users = null;
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() };
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<PlayPoseClipRequest>(op => !op.shouldStopPose && op.poseId == poseToPlayAnimation.poseClip.Id()))),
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
            PoseAnimation poseToStopAnimation = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            poseToStopInput.Value = poseToStopAnimation;

            PoseAnimation poseToPlayAnimation = null;
            poseToPlayInput.Value = poseToPlayAnimation;

            IEnumerable<UMI3DUser> users = null;
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() };
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<PlayPoseClipRequest>(op => op.shouldStopPose && op.poseId == poseToStopAnimation.poseClip.Id()))),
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
            PoseAnimation poseToStopAnimation = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            poseToStopInput.Value = poseToStopAnimation;

            Mock<PoseResource> mockPoseResource2 = new(new PoseDto(), "MockPose2");
            PoseAnimation poseToPlayAnimation = new PoseAnimation(mockPoseResource2.Object, new PoseClip(mockPoseResource2.Object), null);
            poseToPlayInput.Value = poseToPlayAnimation;

            IEnumerable<UMI3DUser> users = null;
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() };
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);

            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<PlayPoseClipRequest>(op => op.shouldStopPose && op.poseId == poseToStopAnimation.poseClip.Id())
                                                                                                       && t.ContainsOperation<PlayPoseClipRequest>(op => !op.shouldStopPose && op.poseId == poseToPlayAnimation.poseClip.Id()))),
                                                                        Times.Once);
        }


        #endregion OnTrigger
    }
}