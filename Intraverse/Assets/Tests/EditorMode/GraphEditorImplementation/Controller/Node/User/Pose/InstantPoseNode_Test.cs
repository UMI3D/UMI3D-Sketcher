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
    [TestFixture, TestOf(typeof(InstantPoseNode))]
    public class InstantPoseNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private InstantPoseNode instantPoseNode;

        private GraphAnchor triggerPlayInput;
        private GraphAnchor triggerStopInput;
        private GraphAnchor poseInput;
        private GraphAnchor usersInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(new HashSet<UMI3DUser>() { new() });

            instantPoseNode = new InstantPoseNode(graphControllerMock.Object, umi3dServerMock.Object);

            graphControllerMock.Setup(x => x.Context).Returns(true);

            triggerPlayInput = instantPoseNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == InstantPoseNode.PLAY_TRIGGER_ANCHOR_LABEL);
            triggerStopInput = instantPoseNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == InstantPoseNode.STOP_TRIGGER_ANCHOR_LABEL);

            poseInput = instantPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == InstantPoseNode.POSE_RESOURCE_ANCHOR_LABEL);
            usersInput = instantPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == InstantPoseNode.USERS_ANCHOR_LABEL);

            triggerOutput = instantPoseNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            wasTriggerOutputCalled = false;
            triggerOutput.AddTriggerOutputListener(() => { wasTriggerOutputCalled = true; });
        }

        #endregion Setup

        #region OnTrigger_Play

        /// <summary>
        /// Given an unstarted server, when triggered, the node should not do anything.
        /// </summary>
        [Test]
        public void OnTrigger_PLay_ServerNotStarted()
        {
            // GIVEN
            graphControllerMock.Setup(x => x.Context).Returns(null);

            // WHEN
            TestDelegate action = () => triggerPlayInput.OnTrigger?.Invoke(triggerPlayInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a undefined pose, when triggered, the node should not do anything except triggers observers.
        /// </summary>
        [Test]
        public void OnTrigger_PLay_NullPose()
        {
            // GIVEN
            poseInput.Value = null;
            usersInput.Value = null;

            // WHEN
            TestDelegate action = () => triggerPlayInput.OnTrigger?.Invoke(triggerPlayInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a invalid pose, when triggered, the node should not do anything except triggers observers.
        /// </summary>
        [Test]
        public void OnTrigger_PLay_NullPoseClip()
        {
            // GIVEN
            poseInput.Value = new PoseAnimation(null, null, null);
            usersInput.Value = null;

            // WHEN
            TestDelegate action = () => triggerPlayInput.OnTrigger?.Invoke(triggerPlayInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a pose and no users, when triggered, the node should dispatch a transaction to play the pose to all users then trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_PLay_NullUsers()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            poseInput.Value = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            usersInput.Value = null;

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() };
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            graphControllerMock.Setup(x => x.Context).Returns(true);

            // WHEN
            triggerPlayInput.OnTrigger?.Invoke(triggerPlayInput, null);

            // THEN
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<LoadEntity>()
                                                                                                        && t.ContainsOperation<PlayPoseClipRequest>((req) => !req.shouldStopPose && req.users.SetEquals(allUsersOnServer)))),
                                                                        Times.Once);
            Assert.IsTrue(wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a pose, when triggered, the node should dispatch a transaction to play the pose only to specified users then trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_PLay()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            poseInput.Value = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            HashSet<UMI3DUser> users = new HashSet<UMI3DUser>() { new() };
            usersInput.Value = users;

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() }.Concat(users).ToHashSet();
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            graphControllerMock.Setup(x => x.Context).Returns(true);

            // WHEN
            triggerPlayInput.OnTrigger?.Invoke(triggerPlayInput, null);

            // THEN
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<LoadEntity>()
                                                                                                        && t.ContainsOperation<PlayPoseClipRequest>((req) => !req.shouldStopPose && req.users.SetEquals(users)))),
                                                                        Times.Once);
            Assert.IsTrue(wasTriggerOutputCalled);
        }

        #endregion OnTrigger_Play

        #region OnTrigger_Stop

        /// <summary>
        /// Given an unstarted server, when triggered, the node should not do anything.
        /// </summary>
        [Test]
        public void OnTrigger_Stop_ServerNotStarted()
        {
            // GIVEN
            graphControllerMock.Setup(x => x.Context).Returns(null);

            // WHEN
            TestDelegate action = () => triggerStopInput.OnTrigger?.Invoke(triggerStopInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a undefined pose, when triggered, the node should not do anything except trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_Stop_NullPose()
        {
            // GIVEN
            poseInput.Value = null;
            usersInput.Value = null;

            // WHEN
            TestDelegate action = () => triggerStopInput.OnTrigger?.Invoke(triggerStopInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a invalid pose, when triggered, the node should not do anything except trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_Stop_NullPoseClip()
        {
            // GIVEN
            poseInput.Value = new PoseAnimation(null, null, null);
            usersInput.Value = null;

            // WHEN
            TestDelegate action = () => triggerStopInput.OnTrigger?.Invoke(triggerStopInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a pose and no users, when triggered, the node should dispatch a transaction to stop the pose to all users and then trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_Stop_NullUsers()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            poseInput.Value = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            usersInput.Value = null;

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() };
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            graphControllerMock.Setup(x => x.Context).Returns(true);

            // WHEN
            triggerStopInput.OnTrigger?.Invoke(triggerStopInput, null);

            // THEN
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<LoadEntity>()
                                                                                                        && t.ContainsOperation<PlayPoseClipRequest>((req) => req.shouldStopPose && req.users.SetEquals(allUsersOnServer)))),
                                                                        Times.Once);
            Assert.IsTrue(wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a pose and a set of users, when triggered, the node should dispatch a transaction to stop the pose only to specified users and then trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_Stop()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            poseInput.Value = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);

            HashSet<UMI3DUser> users = new HashSet<UMI3DUser>() { new() };
            usersInput.Value = users;

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() }.Concat(users).ToHashSet();
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            // WHEN
            triggerStopInput.OnTrigger?.Invoke(triggerStopInput, null);

            // THEN
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<LoadEntity>()
                                                                                                        && t.ContainsOperation<PlayPoseClipRequest>((req) => req.shouldStopPose && req.users.SetEquals(users)))),
                                                                        Times.Once);
            Assert.IsTrue(wasTriggerOutputCalled);
        }

        #endregion OnTrigger_Stop
    }
}