using Intraverse.GraphEditor.Controller.Node.UtilityString;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.UtilityString
{
    [TestOf(typeof(ToStringNode))]
    public class Test_ToStringNode : AbstractNodeTester
    {
        [Test]
        public void Set_PrimitiveType()
        {
            // GIVEN
            ToStringNode node = new(this.graphControllerMock.Object);
            int nb = 4;

            // WHEN
            node.Inputs[0].Trigger(nb);

            // THEN
            Assert.AreEqual(nb.ToString(), node.Outputs[0].Value);
        }

        private class Foo
        {
            public override string ToString() => "Test";
        }

        [Test]
        public void Set_Object()
        {
            // GIVEN
            ToStringNode node = new(this.graphControllerMock.Object);
            Foo foo = new();

            // WHEN
            node.Inputs[0].Trigger(foo);

            // THEN
            Assert.AreEqual(foo.ToString(), node.Outputs[0].Value);
        }

        [Test]
        public void Set_Null()
        {
            // GIVEN
            ToStringNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(string.Empty, node.Outputs[0].Value);
        }
    }
}
