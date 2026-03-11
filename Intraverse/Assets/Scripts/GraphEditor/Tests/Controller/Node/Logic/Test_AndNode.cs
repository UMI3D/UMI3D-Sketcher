using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Logic;
using NUnit.Framework;

namespace Controller.Node.Logic
{
    [TestOf(typeof(AndNode))]
    public class Test_AndNode : Test_AbstractLogicNode
    {
        protected override AbstractLogicNode GetNode() => new AndNode(this.graphControllerMock.Object);

        [Test]
        public void A_And_B()
        {
            // GIVEN
            AndNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, true, true, true);
        }

        [Test]
        public void Not_A_And_B()
        {
            // GIVEN
            AndNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, false, true, false);
        }

        [Test]
        public void A_And_Not_B()
        {
            // GIVEN
            AndNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, true, false, false);
        }

        [Test]
        public void Not_A_And_Not_B()
        {
            // GIVEN
            AndNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, false, false, false);
        }
    }
}
