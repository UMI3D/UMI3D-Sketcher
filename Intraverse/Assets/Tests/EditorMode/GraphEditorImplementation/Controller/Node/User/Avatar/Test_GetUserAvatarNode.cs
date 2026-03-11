using Dreamtime.AvatarManagement;
using Intraverse.GraphEditor.Implementation.Controller.Node.User.Avatar;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.User.Avatar
{
    [TestOf(typeof(GetUserAvatarNode))]
    public class Test_GetUserAvatarNode : AbstractIntraverseNodeTester
    {
        private UMI3DModel avatarModel;

        private Mock<IAvatarManager> avatarManagerMock;
        private Mock<IAvatarTemplate> avatarTemplateMock;

        public override void SetUp()
        {
            base.SetUp();

            GameObject go = new();
            this.avatarModel = go.AddComponent<UMI3DModel>();

            this.avatarManagerMock = new();
            this.avatarTemplateMock = new();
        }

        public override void TearDown()
        {
            base.TearDown();
            GameObject.DestroyImmediate(this.avatarModel.gameObject);
        }

        [Test]
        public void Get_UserValid()
        {
            // GIVEN
            GetUserAvatarNode node = new(this.graphControllerMock.Object, this.avatarManagerMock.Object);
            UMI3DUser user = new();
            node.Inputs[1].Trigger(user);
            AvatarInstance instance = new(user, this.avatarTemplateMock.Object, this.avatarModel);
            this.avatarManagerMock.Setup(a => a.GetAvatarInstance(user)).Returns(instance);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(this.avatarModel, node.Outputs[1].Value);
            this.avatarManagerMock.Verify(a => a.GetAvatarInstance(user), Times.Once);
        }

        [Test]
        public void Get_UserNull()
        {
            // GIVEN
            GetUserAvatarNode node = new(this.graphControllerMock.Object, this.avatarManagerMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsNull(node.Outputs[1].Value);
            this.avatarManagerMock.Verify(a => a.GetAvatarInstance(It.IsAny<UMI3DUser>()), Times.Never);
        }
    }
}
