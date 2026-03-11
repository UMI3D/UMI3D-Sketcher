using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Logic
{
    public abstract class Test_AbstractLogicNode : AbstractNodeTester
    {
        protected abstract AbstractLogicNode GetNode();

        [Test]
        public void DefineNode()
        {
            // GIVEN
            AbstractLogicNode node = GetNode();

            // THEN
            Assert.IsNotEmpty(node.Node.Tooltip);
            Assert.AreEqual(GraphEditorColor.booleanColor, node.Node.Color);
        }

        protected void TestNode(AbstractLogicNode node, bool a, bool b, bool expected)
        {
            node.Inputs[0].Trigger(a);
            node.Inputs[1].Trigger(b);

            Assert.AreEqual(expected, node.Outputs[0].Value);

            // Reset
            node.Inputs[0].Trigger(!a);
            node.Inputs[1].Trigger(!b);

            // Set again in different order
            node.Inputs[1].Trigger(b);
            node.Inputs[0].Trigger(a);

            Assert.AreEqual(expected, node.Outputs[0].Value);
        }
    }
}