using Dreamtime.AvatarManagement;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Avatar;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Avatar
{
    [TestFixture, TestOf(typeof(OnAvatarInstanciatedNode))]
    public class OnAvatarInstanciatedNode_Test : AbstractIntraverseNodeTester
    {
        private OnAvatarInstanciatedNode OnAvatarInstanciatedNode;

        private Mock<IAvatarManager> avatarManagerMock;

        // # inputs
        // no inputs, listen to a manager

        // # outputs
        private GraphAnchor triggerOutput;

        private bool wasTriggerOutputCalled;

        private GraphAnchor userOutput;

        private GraphAnchor avatarModelOutput;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            this.avatarManagerMock = new Mock<IAvatarManager>();

            this.OnAvatarInstanciatedNode = new OnAvatarInstanciatedNode(this.graphControllerMock.Object, this.avatarManagerMock.Object);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            this.triggerOutput = this.OnAvatarInstanciatedNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == OnAvatarInstanciatedNode.TRIGGER_OUTPUT_ANCHOR_LABEL);
            this.wasTriggerOutputCalled = false;
            this.triggerOutput.AddTriggerOutputListener(() => this.wasTriggerOutputCalled = true);

            this.userOutput = this.OnAvatarInstanciatedNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == OnAvatarInstanciatedNode.USER_OUTPUT_ANCHOR_LABEL);

            this.avatarModelOutput = this.OnAvatarInstanciatedNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == OnAvatarInstanciatedNode.AVATAR_MODEL_OUTPUT_ANCHOR_LABEL);
        }

        #endregion Setup

        #region OnAvatarInstanciated

        /// <summary>
        /// Given a null avatar instance returned by the avatar manager,
        /// when the event Handled is raised,
        /// then throw an error because it should not happen.
        /// </summary>
        [Test]
        public void OnAvatarInstanciated_NullAvatarInstance()
        {
            // GIVEN
            AvatarInstance avatarInstance = null;

            // WHEN
            TestDelegate action = () => this.avatarManagerMock.Raise(x => x.Handled += null, avatarInstance);

            // THEN
            Assert.Throws<System.ArgumentNullException>(action);
        }

        /// <summary>
        /// Given an avatar instance with a null model returned by the avatar manager,
        /// when the event Handled is raised,
        /// then trigger with a null model.
        /// </summary>
        [Test]
        public void OnAvatarInstanciated_NullAvatarModel()
        {
            // GIVEN
            UMI3DUser user = new();
            UMI3DModel model = null;
            AvatarInstance avatarInstance = new(user, null, model);

            UMI3DUser returnedUser = null;
            this.userOutput.AddValueOutputListener<UMI3DUser>((userOutput) => returnedUser = userOutput);

            UMI3DModel returnedAvatarModel = null;
            this.avatarModelOutput.AddValueOutputListener<UMI3DModel>((modelOuput) => returnedAvatarModel = modelOuput);

            // WHEN
            TestDelegate action = () => this.avatarManagerMock.Raise(x => x.Handled += null, avatarInstance);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.AreEqual(user, returnedUser);
            Assert.AreEqual(model, returnedAvatarModel);
        }

        /// <summary>
        /// Given an avatar instance with a model returned by the avatar manager,
        /// when the event Handled is raised,
        /// then trigger with the correct user an instanciated model.
        /// </summary>
        [Test]
        public void OnAvatarInstanciated()
        {
            // GIVEN
            UMI3DUser user = new();
            UMI3DModel model = new GameObject().AddComponent<UMI3DModel>();

            AvatarInstance avatarInstance = new(user, null, model);

            UMI3DUser returnedUser = null;
            this.userOutput.AddValueOutputListener<UMI3DUser>((userOutput) => returnedUser = userOutput);

            UMI3DModel returnedAvatarModel = null;
            this.avatarModelOutput.AddValueOutputListener<UMI3DModel>((modelOuput) => returnedAvatarModel = modelOuput);

            // WHEN
            TestDelegate action = () => this.avatarManagerMock.Raise(x => x.Handled += null, avatarInstance);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.AreEqual(user, returnedUser);
            Assert.AreEqual(model, returnedAvatarModel);
        }

        #endregion OnAvatarInstanciated
    }
}