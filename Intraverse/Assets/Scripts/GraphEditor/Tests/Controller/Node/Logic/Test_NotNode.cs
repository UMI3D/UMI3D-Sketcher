using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Logic
{
    [TestOf(typeof(NotNode))]
    public class Test_NotNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            // GIVEN
            NotNode node = new(this.graphControllerMock.Object);

            // THEN
            Assert.IsNotEmpty(node.Node.Tooltip);
            Assert.AreEqual(GraphEditorColor.booleanColor, node.Node.Color);
        }

        [Test]
        public void A()
        {
            // GIVEN
            NotNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(true);

            // THEN
            Assert.IsFalse((bool)node.Outputs[0].Value);
        }

        [Test]
        public void Not_A()
        {
            // GIVEN
            NotNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(false);

            // THEN
            Assert.IsTrue((bool)node.Outputs[0].Value);
        }
    }
}
