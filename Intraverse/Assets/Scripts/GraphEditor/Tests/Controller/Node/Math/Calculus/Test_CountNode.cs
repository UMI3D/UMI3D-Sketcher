using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Math.Calculus
{
    [TestOf(typeof(CountNode))]
    public class Test_CountNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            CountNode node = new(this.graphControllerMock.Object);

            Assert.IsNotNull(node.Node.Tooltip);
            Assert.AreEqual(GraphEditorColor.numberColor, node.Node.Color);
        }

        [Test]
        public void Count_Valid_PositiveStep_Then_Reset()
        {
            CountAndReset(4);
        }

        [Test]
        public void Count_Valid_NegativeStep_Then_Reset()
        {
            CountAndReset(-4);
        }

        private void CountAndReset(int step)
        {
            // GIVEN
            CountNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(step);

            // WHEN (Count)
            int nbIterations = 10;
            for (int i = 0; i < nbIterations; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            // THEN
            object resObj = node.Outputs[0].Value;
            Assert.IsTrue(resObj is int);
            Assert.AreEqual(nbIterations * step, resObj);

            // WHEN (Reset)
            node.Inputs[1].Trigger(null);

            // THEN
            Assert.AreEqual(0, node.Outputs[0].Value);
        }
    }
}