using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Properties;
using NUnit.Framework;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Properties
{
    [TestOf(typeof(GetUserInfoNode))]
    public class Test_GetUserInfoNode : AbstractUMI3DBusinessNodeTest
    {
        [Test]
        public void SetUser_UMI3DCollaborationUser()
        {
            // GIVEN
            GetUserInfoNode node = new(this.graphControllerMock.Object);

            UMI3DCollaborationUser user = new(new()
            {
                displayName = "DisplayName",
                login = "Login",
            })
            {
                language = "Fr",
            };
            Vector3 size = new(0.2f, 1.8f, 0.2f);
            _ = user.userSize.SetValue(size.Dto());

            // WHEN
            node.Inputs[0].Trigger(user);

            // THEN
            Assert.AreEqual("Login", node.Outputs[0].Value);
            Assert.AreEqual("DisplayName", node.Outputs[1].Value);
            Assert.AreEqual("Fr", node.Outputs[2].Value);
            //Assert.IsTrue(node.Outputs[3].Value); Impossible to test HasHeadMountedDisplay :/
            Assert.AreEqual(size, node.Outputs[4].Value);
        }

        [Test]
        public void SetUser_UMI3DUser()
        {
            // GIVEN
            GetUserInfoNode node = new(this.graphControllerMock.Object);

            UMI3DUser user = new();

            // WHEN
            node.Inputs[0].Trigger(user);

            // THEN
            Assert.AreEqual(string.Empty, node.Outputs[0].Value);
            Assert.AreEqual(string.Empty, node.Outputs[1].Value);
            Assert.AreEqual(string.Empty, node.Outputs[2].Value);
            Assert.IsFalse((bool)node.Outputs[3].Value);
            Assert.AreEqual(Vector3.zero, node.Outputs[4].Value);
        }
    }
}