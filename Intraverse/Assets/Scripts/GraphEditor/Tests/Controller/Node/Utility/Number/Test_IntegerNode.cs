using Intraverse.GraphEditor.Controller.Node.UtilityNumber;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.UtilityLogic
{
    [TestOf(typeof(IntegerNode))]
    public class Test_IntegerNode : AbstractNodeTester
    {
        [Test]
        public void SetInteger_Integer()
        {
            // GIVEN
            IntegerNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(1);

            // THEN
            Assert.AreEqual(1, node.Outputs[0].Value);
        }

        [Test]
        public void SetInteger_Float()
        {
            // GIVEN
            IntegerNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(5.7f);

            // THEN
            Assert.AreEqual(5, node.Outputs[0].Value);
        }

        [Test]
        public void SetInteger_Bool()
        {
            // GIVEN
            IntegerNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(true);

            // THEN
            Assert.AreEqual(1, node.Outputs[0].Value);
        }

        [Test]
        public void SetInteger_Text()
        {
            // GIVEN
            IntegerNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger("Test");

            // THEN
            Assert.AreEqual(0, node.Outputs[0].Value);
        }
    }
}
