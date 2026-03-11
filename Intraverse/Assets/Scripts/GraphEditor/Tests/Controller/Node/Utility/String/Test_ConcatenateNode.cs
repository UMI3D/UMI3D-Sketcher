using Intraverse.GraphEditor.Controller.Node.UtilityString;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.UtilityString
{
    [TestOf(typeof(ConcatenateNode))]
    public class Test_ConcatenateNode : AbstractNodeTester
    {
        [Test]
        public void Concatenate_String_String()
        {
            // GIVEN
            ConcatenateNode node = new(this.graphControllerMock.Object);
            string strA = "strA";
            string strB = "strB";

            // WHEN
            node.Inputs[0].Trigger(strA);
            node.Inputs[1].Trigger(strB);

            // THEN
            Assert.AreEqual(strA + strB, node.Outputs[0].Value);
        }

        [Test]
        public void Concatenate_String_Float()
        {
            // GIVEN
            ConcatenateNode node = new(this.graphControllerMock.Object);
            string strA = "strA";
            float f = 16f;

            // WHEN
            node.Inputs[0].Trigger(strA);
            node.Inputs[1].Trigger(f);

            // THEN
            Assert.AreEqual(strA, node.Outputs[0].Value);
        }

        [Test]
        public void Concatenate_Foo_Float()
        {
            // GIVEN
            ConcatenateNode node = new(this.graphControllerMock.Object);
            string str = "str";
            Foo foo = new();

            // WHEN

            node.Inputs[0].Trigger(foo);
            node.Inputs[1].Trigger(str);

            // THEN
            Assert.AreEqual(str, node.Outputs[0].Value);
        }

        private class Foo
        {
        }
    }
}
