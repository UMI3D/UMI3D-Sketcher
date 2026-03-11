using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Umi3d.LifeCycle;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.LifeCycle
{
    [TestOf(typeof(OnStartNode))]
    public class Test_OnStartNode : AbstractIntraverseNodeTester
    {
        [Test]
        public void DefineNode()
        {
            OnStartNode node = new(this.graphControllerMock.Object);

            Assert.AreEqual(GraphEditorColor.eventColor, node.Node.Color);
        }

        [Test]
        public void ListenToEvent()
        {
            // GIVEN
            OnStartNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.graphControllerMock.Raise(g => g.OnStart += null);

            // THEN
            Assert.IsTrue(trigger);
        }

        [Test]
        public void ListenToEvent_NullContext()
        {
            // GIVEN
            OnStartNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            this.graphControllerMock.Raise(g => g.OnStart += null);

            // THEN
            Assert.IsFalse(trigger);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            OnStartNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.OnDelete();

            // WHEN
            this.graphControllerMock.Raise(g => g.OnStart += null);

            // THEN
            Assert.IsFalse(trigger);
        }
    }
}
