using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Action
{
    [TestOf(typeof(CanUnmuteMicrophoneRequestNode))]
    public class Test_CanUnmuteMicrophoneRequestNode : AbstractUMI3DBusinessNodeTest
    {
        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            CanUnmuteMicrophoneRequestNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[1].Trigger(users);
            bool canUnmute = false;
            node.Inputs[2].Trigger(canUnmute);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(trigger);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<CanUnmuteMicrophoneRequest>(op =>
                op != null
                && op.canUnmute == canUnmute
                && op.users.Count == users.Count
            ), true), Times.Once());
        }

        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            CanUnmuteMicrophoneRequestNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<UMI3DUser> users = null;
            node.Inputs[1].Trigger(users);
            bool canUnmute = false;
            node.Inputs[2].Trigger(canUnmute);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(trigger);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<CanUnmuteMicrophoneRequest>(op =>
                op != null
                && op.canUnmute == canUnmute
                && op.users.Count == 0
            ), true), Times.Once());
        }

        [Test]
        public void Trigger_NullContext()
        {
            // GIVEN
            CanUnmuteMicrophoneRequestNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<UMI3DUser> users = null;
            node.Inputs[1].Trigger(users);
            bool canUnmute = false;
            node.Inputs[2].Trigger(canUnmute);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(trigger);

            // THEN
            Assert.IsFalse(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<Operation>(), It.IsAny<bool>()), Times.Never());
        }
    }
}
