using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Logic;
using NUnit.Framework;

namespace Controller.Node.Logic
{
    [TestOf(typeof(OrNode))]
    public class Test_OrNode : Test_AbstractLogicNode
    {
        protected override AbstractLogicNode GetNode() => new OrNode(this.graphControllerMock.Object);

        [Test]
        public void A_And_B()
        {
            // GIVEN
            OrNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, true, true, expected: true);
        }

        [Test]
        public void Not_A_And_B()
        {
            // GIVEN
            OrNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, false, true, true);
        }

        [Test]
        public void A_And_Not_B()
        {
            // GIVEN
            OrNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, true, false, true);
        }

        [Test]
        public void Not_A_And_Not_B()
        {
            // GIVEN
            OrNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, false, false, false);
        }
    }
}
