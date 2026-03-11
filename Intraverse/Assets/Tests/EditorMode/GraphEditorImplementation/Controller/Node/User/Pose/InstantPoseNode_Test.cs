using Dreamtime.Pose;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Intraverse.GraphEditor.TestUtils;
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
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(new HashSet<UMI3DUser>() { new() });

            this.instantPoseNode = new InstantPoseNode(this.graphControllerMock.Object, this.umi3dServerMock.Object);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            this.triggerPlayInput = this.instantPoseNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == InstantPoseNode.PLAY_TRIGGER_ANCHOR_LABEL);
            this.triggerStopInput = this.instantPoseNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == InstantPoseNode.STOP_TRIGGER_ANCHOR_LABEL);

            this.poseInput = this.instantPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == InstantPoseNode.POSE_RESOURCE_ANCHOR_LABEL);
            this.usersInput = this.instantPoseNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == InstantPoseNode.USERS_ANCHOR_LABEL);

            this.triggerOutput = this.instantPoseNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            this.wasTriggerOutputCalled = false;
            this.triggerOutput.AddTriggerOutputListener(() => { this.wasTriggerOutputCalled = true; });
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
            this.graphControllerMock.Setup(x => x.Context).Returns(null);

            // WHEN
            TestDelegate action = () => this.triggerPlayInput.OnTrigger?.Invoke(this.triggerPlayInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a undefined pose, when triggered, the node should not do anything except triggers observers.
        /// </summary>
        [Test]
        public void OnTrigger_PLay_NullPose()
        {
            // GIVEN
            this.poseInput.Value = null;
            this.usersInput.Value = null;

            // WHEN
            TestDelegate action = () => this.triggerPlayInput.OnTrigger?.Invoke(this.triggerPlayInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a invalid pose, when triggered, the node should not do anything except triggers observers.
        /// </summary>
        [Test]
        public void OnTrigger_PLay_NullPoseClip()
        {
            // GIVEN
            this.poseInput.Value = new PoseAnimation(null, null, null);
            this.usersInput.Value = null;

            // WHEN
            TestDelegate action = () => this.triggerPlayInput.OnTrigger?.Invoke(this.triggerPlayInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a pose and no users, when triggered, the node should dispatch a transaction to play the pose to all users then trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_PLay_NullUsers()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            this.poseInput.Value = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.usersInput.Value = null;

            HashSet<UMI3DUser> allUsersOnServer = new() { new(), new() };
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            // WHEN
            this.triggerPlayInput.OnTrigger?.Invoke(this.triggerPlayInput, null);

            // THEN
            this.umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<LoadEntity>()
                                                                                                        && t.ContainsOperation<PlayPoseClipRequest>((req) => !req.shouldStopPose && req.users.SetEquals(allUsersOnServer)))),
                                                                        Times.Once);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a pose, when triggered, the node should dispatch a transaction to play the pose only to specified users then trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_PLay()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            this.poseInput.Value = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            HashSet<UMI3DUser> users = new() { new() };
            this.usersInput.Value = users;

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() }.Concat(users).ToHashSet();
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            // WHEN
            this.triggerPlayInput.OnTrigger?.Invoke(this.triggerPlayInput, null);

            // THEN
            this.umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<LoadEntity>()
                                                                                                        && t.ContainsOperation<PlayPoseClipRequest>((req) => !req.shouldStopPose && req.users.SetEquals(users)))),
                                                                        Times.Once);
            Assert.IsTrue(this.wasTriggerOutputCalled);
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
            this.graphControllerMock.Setup(x => x.Context).Returns(null);

            // WHEN
            TestDelegate action = () => this.triggerStopInput.OnTrigger?.Invoke(this.triggerStopInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsFalse(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a undefined pose, when triggered, the node should not do anything except trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_Stop_NullPose()
        {
            // GIVEN
            this.poseInput.Value = null;
            this.usersInput.Value = null;

            // WHEN
            TestDelegate action = () => this.triggerStopInput.OnTrigger?.Invoke(this.triggerStopInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a invalid pose, when triggered, the node should not do anything except trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_Stop_NullPoseClip()
        {
            // GIVEN
            this.poseInput.Value = new PoseAnimation(null, null, null);
            this.usersInput.Value = null;

            // WHEN
            TestDelegate action = () => this.triggerStopInput.OnTrigger?.Invoke(this.triggerStopInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a pose and no users, when triggered, the node should dispatch a transaction to stop the pose to all users and then trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_Stop_NullUsers()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            this.poseInput.Value = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);
            this.usersInput.Value = null;

            HashSet<UMI3DUser> allUsersOnServer = new() { new(), new() };
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            // WHEN
            this.triggerStopInput.OnTrigger?.Invoke(this.triggerStopInput, null);

            // THEN
            this.umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<LoadEntity>()
                                                                                                        && t.ContainsOperation<PlayPoseClipRequest>((req) => req.shouldStopPose && req.users.SetEquals(allUsersOnServer)))),
                                                                        Times.Once);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        /// <summary>
        /// Given a pose and a set of users, when triggered, the node should dispatch a transaction to stop the pose only to specified users and then trigger observers.
        /// </summary>
        [Test]
        public void OnTrigger_Stop()
        {
            // GIVEN
            Mock<PoseResource> mockPoseResource = new(new PoseDto(), "MockPose");
            this.poseInput.Value = new PoseAnimation(mockPoseResource.Object, new PoseClip(mockPoseResource.Object), null);

            HashSet<UMI3DUser> users = new() { new() };
            this.usersInput.Value = users;

            HashSet<UMI3DUser> allUsersOnServer = new HashSet<UMI3DUser>() { new(), new() }.Concat(users).ToHashSet();
            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersOnServer);

            // WHEN
            this.triggerStopInput.OnTrigger?.Invoke(this.triggerStopInput, null);

            // THEN
            this.umi3dServerMock.Verify(x => x.DispatchTransaction(It.Is<Transaction>(t => t.ContainsOperation<LoadEntity>()
                                                                                                        && t.ContainsOperation<PlayPoseClipRequest>((req) => req.shouldStopPose && req.users.SetEquals(users)))),
                                                                        Times.Once);
            Assert.IsTrue(this.wasTriggerOutputCalled);
        }

        #endregion OnTrigger_Stop
    }
}