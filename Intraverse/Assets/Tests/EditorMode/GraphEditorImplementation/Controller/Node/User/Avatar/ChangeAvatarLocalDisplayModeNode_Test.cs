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
    public class ChangeAvatarLocalDisplayModeNode_Test : AbstractNodeTest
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

            umi3dServerMock = new();
            avatarManagerMock = new();

            changeAvatarLocalDisplayModeNode = new(graphControllerMock.Object, umi3dServerMock.Object, avatarManagerMock.Object);

            graphControllerMock.Setup(x => x.Context).Returns(true);

            triggerInput = changeAvatarLocalDisplayModeNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == ChangeAvatarLocalDisplayModeNode.TRIGGER_ANCHOR_LABEL);
            displayModeInput = changeAvatarLocalDisplayModeNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == ChangeAvatarLocalDisplayModeNode.LOCAL_DISPLAY_MODE_ANCHOR_LABEL);
            usersInput = changeAvatarLocalDisplayModeNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == ChangeAvatarLocalDisplayModeNode.USER_ANCHOR_LABEL);

            triggerOutput = changeAvatarLocalDisplayModeNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == ChangeAvatarLocalDisplayModeNode.TRIGGER_OUTPUT_ANCHOR_LABEL);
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

            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(usersModeOnServer.Keys.ToHashSet()).Verifiable();
            avatarManagerMock.Setup(x => x.ChangeLocalDisplayMode(It.IsAny<UMI3DUser>(), It.IsAny<AvatarLocalDisplayMode>()))
                            .Returns(new List<Operation>())
                            .Callback((UMI3DUser user, AvatarLocalDisplayMode requestedMode) => usersModeOnServer[user] = requestedMode)
                            .Verifiable();

            AvatarInstance fakeAvatarInstance = new AvatarInstance(new(), null, null);
            fakeAvatarInstance.displayMode = new UpperBodyNoHeadAvatarDisplayMode();
            avatarManagerMock.Setup(x => x.GetAvatarInstance(It.IsAny<UMI3DUser>())).Returns(fakeAvatarInstance);

            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Verifiable();

            usersInput.Value = null;
            AvatarLocalDisplayMode localDisplayMode = AvatarLocalDisplayMode.FULL_BODY;
            displayModeInput.Value = localDisplayMode;

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            umi3dServerMock.Verify();
            avatarManagerMock.Verify();
            foreach (var (user, mode) in usersModeOnServer)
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

            avatarManagerMock.Setup(x => x.ChangeLocalDisplayMode(It.IsAny<UMI3DUser>(), It.IsAny<AvatarLocalDisplayMode>()))
                            .Returns(new List<Operation>())
                            .Callback((UMI3DUser user, AvatarLocalDisplayMode requestedMode) => usersModeOnServer[user] = requestedMode)
                            .Verifiable();

            AvatarInstance fakeAvatarInstance = new AvatarInstance(new(), null, null);
            fakeAvatarInstance.displayMode = new UpperBodyNoHeadAvatarDisplayMode();
            avatarManagerMock.Setup(x => x.GetAvatarInstance(It.IsAny<UMI3DUser>())).Returns(fakeAvatarInstance);

            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Verifiable();

            usersInput.Value = userToChangeModeFor;
            AvatarLocalDisplayMode localDisplayMode = AvatarLocalDisplayMode.FULL_BODY;
            displayModeInput.Value = localDisplayMode;

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            umi3dServerMock.Verify();
            avatarManagerMock.Verify();
            foreach (var (user, mode) in usersModeOnServer)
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

            avatarManagerMock.Setup(x => x.ChangeLocalDisplayMode(It.IsAny<UMI3DUser>(), It.IsAny<AvatarLocalDisplayMode>()))
                            .Returns(new List<Operation>())
                            .Callback((UMI3DUser user, AvatarLocalDisplayMode requestedMode) => usersModeOnServer[user] = requestedMode)
                            .Verifiable();

            AvatarInstance fakeAvatarInstance = new AvatarInstance(new(), null, null);
            fakeAvatarInstance.displayMode = new UpperBodyNoHeadAvatarDisplayMode();
            avatarManagerMock.Setup(x => x.GetAvatarInstance(It.IsAny<UMI3DUser>())).Returns(fakeAvatarInstance);

            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Verifiable();

            usersInput.Value = usersToChangeModeFor;
            AvatarLocalDisplayMode localDisplayMode = AvatarLocalDisplayMode.FULL_BODY;
            displayModeInput.Value = localDisplayMode;

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            umi3dServerMock.Verify();
            avatarManagerMock.Verify();
            foreach (var (user, mode) in usersModeOnServer)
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