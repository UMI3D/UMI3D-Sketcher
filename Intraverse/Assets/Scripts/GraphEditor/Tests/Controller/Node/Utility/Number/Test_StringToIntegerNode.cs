using Intraverse.GraphEditor.Controller.Node.UtilityNumber;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.UtilityLogic
{
    [TestOf(typeof(StringToIntegerNode))]
    public class Test_StringToIntegerNode : AbstractNodeTester
    {
        [Test]
        public void Set_Null()
        {
            // GIVEN
            StringToIntegerNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(0, node.Outputs[0].Value);
        }

        [Test]
        public void Set_Integer()
        {
            // GIVEN
            StringToIntegerNode node = new(this.graphControllerMock.Object);
            int value = 42;

            // WHEN
            node.Inputs[0].Trigger((value).ToString());

            // THEN
            Assert.AreEqual(value, node.Outputs[0].Value);
        }

        [Test]
        public void Set_Other()
        {
            // GIVEN
            StringToIntegerNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger("JumpingFox");

            // THEN
            Assert.AreEqual(0, node.Outputs[0].Value);
        }
    }
}
