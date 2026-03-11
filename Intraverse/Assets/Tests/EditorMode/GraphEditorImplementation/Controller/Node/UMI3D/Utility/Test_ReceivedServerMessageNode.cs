using Intraverse.GraphEditor.Controller.Node.Utility;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using umi3d.edk.collaboration;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Utility
{
    [TestOf(typeof(ReceivedServerMessageNode))]
    public class Test_ReceivedServerMessageNode : AbstractUMI3DBusinessNodeTest
    {
        [Test]
        public void ListenToMessage()
        {
            // GIVEN
            ReceivedServerMessageNode node = new(this.graphControllerMock.Object);
            UMI3DServerUser serverUser = new(new());
            string message = "Message";
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            serverUser.ReceivedMessage(message);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(serverUser, node.Outputs[1].Value);
            Assert.AreEqual(message, node.Outputs[2].Value);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            ReceivedServerMessageNode node = new(this.graphControllerMock.Object);
            UMI3DServerUser serverUser = new(new());
            string message = "Message";
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.OnDelete();

            // WHEN
            serverUser.ReceivedMessage(message);

            // THEN
            Assert.IsFalse(trigger);
            Assert.IsNull(node.Outputs[0].Value);
            Assert.IsNull(node.Outputs[1].Value);
        }
    }
}
