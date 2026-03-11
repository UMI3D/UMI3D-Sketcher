using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Logic;
using NUnit.Framework;

namespace Controller.Node.Logic
{
    [TestOf(typeof(NandNode))]
    public class Test_NandNode : Test_AbstractLogicNode
    {
        protected override AbstractLogicNode GetNode() => new NandNode(this.graphControllerMock.Object);

        [Test]
        public void A_And_B()
        {
            // GIVEN
            NandNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, true, true, expected: false);
        }

        [Test]
        public void Not_A_And_B()
        {
            // GIVEN
            NandNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, false, true, true);
        }

        [Test]
        public void A_And_Not_B()
        {
            // GIVEN
            NandNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, true, false, true);
        }

        [Test]
        public void Not_A_And_Not_B()
        {
            // GIVEN
            NandNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestNode(node, false, false, true);
        }
    }
}
