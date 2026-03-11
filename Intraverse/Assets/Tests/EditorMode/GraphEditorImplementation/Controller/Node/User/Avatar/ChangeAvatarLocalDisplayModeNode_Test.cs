using Dreamtime.AvatarManagement;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Avatar;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Avatar
{
    [TestFixture, TestOf(typeof(ChangeAvatarLocalDisplayModeNode))]
    public class ChangeAvatarLocalDisplayModeNode_Test : AbstractIntraverseNodeTester
    {
        private ChangeAvatarLocalDisplayModeNode changeAvatarLocalDisplayModeNode;

        private Mock<IUMI3DServer> umi3dServerMock;
        private Mock<IAvatarManager> avatarManagerMock;

        // # inputs
        private GraphAnchor triggerInput;

        private GraphAnchor displayModeInput;
        private GraphAnchor usersInput;

        // # outputs
        private GraphAnchor triggerOutput;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            this.umi3dServerMock = new();
            this.avatarManagerMock = new();

            this.changeAvatarLocalDisplayModeNode = new(this.graphControllerMock.Object, this.umi3dServerMock.Object, this.avatarManagerMock.Object);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            this.triggerInput = this.changeAvatarLocalDisplayModeNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == ChangeAvatarLocalDisplayModeNode.TRIGGER_ANCHOR_LABEL);
            this.displayModeInput = this.changeAvatarLocalDisplayModeNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == ChangeAvatarLocalDisplayModeNode.LOCAL_DISPLAY_MODE_ANCHOR_LABEL);
            this.usersInput = this.changeAvatarLocalDisplayModeNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == ChangeAvatarLocalDisplayModeNode.USER_ANCHOR_LABEL);

            this.triggerOutput = this.changeAvatarLocalDisplayModeNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == ChangeAvatarLocalDisplayModeNode.TRIGGER_OUTPUT_ANCHOR_LABEL);
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given a null users as input,
        /// when the input trigger is triggered,
        /// then the local display mode should change for all users.
        /// </summary>
        [Test]
        public void OnTrigger_NullUsers()
        {
            // GIVEN
            Dictionary<UMI3DUser, AvatarLocalDisplayMode> usersModeOnServer = new()
            {
                [new()] = AvatarLocalDisplayMode.NO_BODY,
                [new()] = AvatarLocalDisplayMode.FULL_BODY_NO_HEAD,
            };

            this.umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(usersModeOnServer.Keys.ToHashSet()).Verifiable();
            this.avatarManagerMock.Setup(x => x.ChangeLocalDisplayMode(It.IsAny<UMI3DUser>(), It.IsAny<AvatarLocalDisplayMode>()))
                            .Returns(new List<Operation>())
                            .Callback((UMI3DUser user, AvatarLocalDisplayMode requestedMode) => usersModeOnServer[user] = requestedMode)
                            .Verifiable();

            AvatarInstance fakeAvatarInstance = new(new(), null, null);
            fakeAvatarInstance.displayMode = new UpperBodyNoHeadAvatarDisplayMode();
            this.avatarManagerMock.Setup(x => x.GetAvatarInstance(It.IsAny<UMI3DUser>())).Returns(fakeAvatarInstance);

            this.umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Verifiable();

            this.usersInput.Value = null;
            AvatarLocalDisplayMode localDisplayMode = AvatarLocalDisplayMode.FULL_BODY;
            this.displayModeInput.Value = localDisplayMode;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            this.umi3dServerMock.Verify();
            this.avatarManagerMock.Verify();
            foreach ((UMI3DUser user, AvatarLocalDisplayMode mode) in usersModeOnServer)
            {
                Assert.AreEqual(localDisplayMode, mode);
            }
        }

        /// <summary>
        /// Given one user a input,
        /// when the input trigger is triggered,
        /// then the local display mode should change for this user only.
        /// </summary>
        [Test]
        public void OnTrigger_OneUser()
        {
            // GIVEN
            UMI3DUser userToChangeModeFor = new();
            Dictionary<UMI3DUser, AvatarLocalDisplayMode> usersModeOnServer = new()
            {
                [userToChangeModeFor] = AvatarLocalDisplayMode.NO_BODY,
                [new()] = AvatarLocalDisplayMode.FULL_BODY_NO_HEAD,
            };

            Dictionary<UMI3DUser, AvatarLocalDisplayMode> usersModeOnServerBefore = usersModeOnServer.ToDictionary(x => x.Key, y => y.Value);

            this.avatarManagerMock.Setup(x => x.ChangeLocalDisplayMode(It.IsAny<UMI3DUser>(), It.IsAny<AvatarLocalDisplayMode>()))
                            .Returns(new List<Operation>())
                            .Callback((UMI3DUser user, AvatarLocalDisplayMode requestedMode) => usersModeOnServer[user] = requestedMode)
                            .Verifiable();

            AvatarInstance fakeAvatarInstance = new(new(), null, null);
            fakeAvatarInstance.displayMode = new UpperBodyNoHeadAvatarDisplayMode();
            this.avatarManagerMock.Setup(x => x.GetAvatarInstance(It.IsAny<UMI3DUser>())).Returns(fakeAvatarInstance);

            this.umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Verifiable();

            this.usersInput.Value = userToChangeModeFor;
            AvatarLocalDisplayMode localDisplayMode = AvatarLocalDisplayMode.FULL_BODY;
            this.displayModeInput.Value = localDisplayMode;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            this.umi3dServerMock.Verify();
            this.avatarManagerMock.Verify();
            foreach ((UMI3DUser user, AvatarLocalDisplayMode mode) in usersModeOnServer)
            {
                if (user == userToChangeModeFor)
                    Assert.AreEqual(localDisplayMode, mode);
                else
                    Assert.AreEqual(usersModeOnServerBefore[user], mode);
            }
        }

        /// <summary>
        /// Given several users as input,
        /// when the input trigger is triggered,
        /// then the local display mode should change for all users passed as input.
        /// </summary>
        [Test]
        public void OnTrigger_SeveralUser()
        {
            // GIVEN
            List<UMI3DUser> usersToChangeModeFor = new() { new(), new() };
            Dictionary<UMI3DUser, AvatarLocalDisplayMode> usersModeOnServer = new()
            {
                [usersToChangeModeFor[0]] = AvatarLocalDisplayMode.NO_BODY,
                [usersToChangeModeFor[1]] = AvatarLocalDisplayMode.NO_BODY,
                [new()] = AvatarLocalDisplayMode.FULL_BODY_NO_HEAD,
            };

            Dictionary<UMI3DUser, AvatarLocalDisplayMode> usersModeOnServerBefore = usersModeOnServer.ToDictionary(x => x.Key, y => y.Value);

            this.avatarManagerMock.Setup(x => x.ChangeLocalDisplayMode(It.IsAny<UMI3DUser>(), It.IsAny<AvatarLocalDisplayMode>()))
                            .Returns(new List<Operation>())
                            .Callback((UMI3DUser user, AvatarLocalDisplayMode requestedMode) => usersModeOnServer[user] = requestedMode)
                            .Verifiable();

            AvatarInstance fakeAvatarInstance = new(new(), null, null);
            fakeAvatarInstance.displayMode = new UpperBodyNoHeadAvatarDisplayMode();
            this.avatarManagerMock.Setup(x => x.GetAvatarInstance(It.IsAny<UMI3DUser>())).Returns(fakeAvatarInstance);

            this.umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Verifiable();

            this.usersInput.Value = usersToChangeModeFor;
            AvatarLocalDisplayMode localDisplayMode = AvatarLocalDisplayMode.FULL_BODY;
            this.displayModeInput.Value = localDisplayMode;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            this.umi3dServerMock.Verify();
            this.avatarManagerMock.Verify();
            foreach ((UMI3DUser user, AvatarLocalDisplayMode mode) in usersModeOnServer)
            {
                if (usersToChangeModeFor.Contains(user))
                    Assert.AreEqual(localDisplayMode, mode);
                else
                    Assert.AreEqual(usersModeOnServerBefore[user], mode);
            }
        }

        #endregion OnTrigger
    }
}