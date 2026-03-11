using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Umi3d.LifeCycle;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.LifeCycle
{
    [TestOf(typeof(OnUpdateNode))]
    public class Test_OnUpdateNode : AbstractIntraverseNodeTester
    {
        [Test]
        public void DefineNode()
        {
            OnUpdateNode node = new(this.graphControllerMock.Object);

            Assert.AreEqual(GraphEditorColor.eventColor, node.Node.Color);
        }

        [Test]
        public void ListenToEvent()
        {
            // GIVEN
            OnUpdateNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            float deltaTime = -1f;
            node.Outputs[1].AddValueOutputListener(f => deltaTime = (float)f);

            // WHEN
            this.graphControllerMock.Raise(g => g.OnUpdate += null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.GreaterOrEqual(deltaTime, 0f);
        }

        [Test]
        public void ListenToEvent_NullContext()
        {
            // GIVEN
            OnUpdateNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);
            float deltaTime = -1f;
            node.Outputs[1].AddValueOutputListener(f => deltaTime = (float)f);

            // WHEN
            this.graphControllerMock.Raise(g => g.OnUpdate += null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.AreEqual(-1f, deltaTime);
        }

        [Test]
        public void OnUpdate()
        {
            // GIVEN
            OnUpdateNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            float deltaTime = -1f;
            node.Outputs[1].AddValueOutputListener(f => deltaTime = (float)f);
            node.OnDelete();

            // WHEN
            this.graphControllerMock.Raise(g => g.OnUpdate += null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.AreEqual(-1f, deltaTime);
        }
    }
}
