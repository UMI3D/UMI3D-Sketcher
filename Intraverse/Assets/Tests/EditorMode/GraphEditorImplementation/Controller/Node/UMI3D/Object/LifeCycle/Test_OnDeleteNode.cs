using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Umi3d.LifeCycle;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.LifeCycle
{
    [TestOf(typeof(OnDeleteNode))]
    public class Test_OnDeleteNode : AbstractIntraverseNodeTester
    {
        [Test]
        public void DefineNode()
        {
            OnDeleteNode node = new(this.graphControllerMock.Object);

            Assert.AreEqual(GraphEditorColor.eventColor, node.Node.Color);
        }

        [Test]
        public void ListenToEvent()
        {
            // GIVEN
            OnDeleteNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.graphControllerMock.Raise(g => g.OnDelete += null);

            // THEN
            Assert.IsTrue(trigger);
        }

        [Test]
        public void ListenToEvent_NullContext()
        {
            // GIVEN
            OnDeleteNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            this.graphControllerMock.Raise(g => g.OnDelete += null);

            // THEN
            Assert.IsFalse(trigger);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            OnDeleteNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.OnDelete();

            // WHEN
            this.graphControllerMock.Raise(g => g.OnDelete += null);

            // THEN
            Assert.IsFalse(trigger);
        }
    }
}
