using Intraverse.GraphEditor.Controller.Node.UtilityLogic;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.UtilityLogic
{
    [TestOf(typeof(BooleanNode))]
    public class Test_BooleanNode : AbstractNodeTester
    {
        [Test]
        public void SetBool_True()
        {
            // GIVEN
            BooleanNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(true);

            // THEN
            Assert.IsTrue((bool)node.Outputs[0].Value);
        }

        [Test]
        public void SetBool_False()
        {
            // GIVEN
            BooleanNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(false);

            // THEN
            Assert.IsFalse((bool)node.Outputs[0].Value);
        }

        [Test]
        public void SetBool_Int()
        {
            // GIVEN
            BooleanNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(1);

            // THEN
            Assert.IsTrue((bool)node.Outputs[0].Value);
        }

        [Test]
        public void SetBool_Text()
        {
            // GIVEN
            BooleanNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger("Test");

            // THEN
            Assert.IsFalse((bool)node.Outputs[0].Value);
        }
    }
}
