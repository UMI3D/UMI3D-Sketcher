using Intraverse.GraphEditor.Controller.Node.UtilityString;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.UtilityString
{
    [TestOf(typeof(StringNode))]
    public class Test_StringNode : AbstractNodeTester
    {
        [Test]
        public void SetString_String()
        {
            // GIVEN
            StringNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger("Test");

            // THEN
            Assert.AreEqual("Test", node.Outputs[0].Value);
        }

        [Test]
        public void SetString_Int()
        {
            // GIVEN
            StringNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(1);

            // THEN
            Assert.AreEqual("1", node.Outputs[0].Value);
        }

        [Test]
        public void SetString_Object()
        {
            // GIVEN
            StringNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(new Foo());

            // THEN
            Assert.AreEqual(new Foo().ToString(), node.Outputs[0].Value);
        }

        [Test]
        public void SetString_Null()
        {
            // GIVEN
            StringNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(string.Empty, node.Outputs[0].Value);
        }

        private class Foo
        {
        }
    }
}
