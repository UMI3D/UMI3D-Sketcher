using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Logic;
using NUnit.Framework;

namespace Controller.Node.Logic
{
    [TestOf(typeof(NorNode))]
    public class Test_NorNode : Test_AbstractLogicNode
    {
        protected override AbstractLogicNode GetNode() => new NorNode(this.graphControllerMock.Object);

        [Test]
        public void A_And_B()
        {
            // GIVEN
            NorNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, true, true, expected: false);
        }

        [Test]
        public void Not_A_And_B()
        {
            // GIVEN
            NorNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, false, true, false);
        }

        [Test]
        public void A_And_Not_B()
        {
            // GIVEN
            NorNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, true, false, false);
        }

        [Test]
        public void Not_A_And_Not_B()
        {
            // GIVEN
            NorNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, false, false, true);
        }
    }
}
