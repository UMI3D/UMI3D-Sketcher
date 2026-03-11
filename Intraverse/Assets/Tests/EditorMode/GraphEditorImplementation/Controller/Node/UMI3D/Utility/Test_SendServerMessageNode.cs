using Intraverse.GraphEditor.Controller.Node.Utility;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.common.collaboration.dto.signaling;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Utility
{
    [TestOf(typeof(SendServerMessageNode))]
    public class Test_SendServerMessageNode : AbstractUMI3DBusinessNodeTest
    {
        private class TestUMI3DServerUser : UMI3DServerUser
        {
            public bool MessageSent { get; private set; } = false;

            public string Message { get; private set; } = string.Empty;

            public TestUMI3DServerUser(RegisterIdentityDto identity) : base(identity)
            {
            }

            public override void SendMessageToThisServer(string message)
            {
                base.SendMessageToThisServer(message);
                this.MessageSent = true;
                this.Message = message;
            }
        }

        [Test]
        public void Trigger()
        {
            // GIVEN
            SendServerMessageNode node = new(this.graphControllerMock.Object);
            List<UMI3DUser> users = new() { new(), new TestUMI3DServerUser(new()), new TestUMI3DServerUser(new()) };
            node.Inputs[1].Trigger(users);
            string message = "Hello world";
            node.Inputs[2].Trigger(message);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            foreach (UMI3DUser user in users)
            {
                if (user is TestUMI3DServerUser testUser)
                {
                    Assert.IsTrue(testUser.MessageSent);
                    Assert.AreEqual(message, testUser.Message);
                }
            }
        }
    }
}
