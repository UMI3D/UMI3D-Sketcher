using Intraverse.GraphEditor.Controller.Node.UtilityNumber;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.UtilityLogic
{
    [TestOf(typeof(FloatNode))]
    public class Test_FloatNode : AbstractNodeTester
    {
        [Test]
        public void SetFloat_Float()
        {
            // GIVEN
            FloatNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(1f);

            // THEN
            Assert.AreEqual(1f, node.Outputs[0].Value);
        }

        [Test]
        public void SetFloat_Int()
        {
            // GIVEN
            FloatNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(1);

            // THEN
            Assert.AreEqual(1f, node.Outputs[0].Value);
        }

        [Test]
        public void SetFloat_Bool()
        {
            // GIVEN
            FloatNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(true);

            // THEN
            Assert.AreEqual(1f, node.Outputs[0].Value);
        }

        [Test]
        public void SetFloat_Text()
        {
            // GIVEN
            FloatNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger("Test");

            // THEN
            Assert.AreEqual(0f, node.Outputs[0].Value);
        }
    }
}
