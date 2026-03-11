using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Flow
{
    [TestOf(typeof(SwitchNode))]

    public class Test_SwitchNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            SwitchNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public void Switch_On()
        {
            // GIVEN
            SwitchNode node = new(this.graphControllerMock.Object);
            bool triggered = false;
            object value = null;
            node.Outputs[0].AddValueOutputListener((o) =>
            {
                triggered = true;
                value = o;
            });
            node.Inputs[0].Trigger(true);
            object data = new string("Test");

            // WHEN
            node.Inputs[1].Trigger(data);

            // THEN
            Assert.IsTrue(triggered);
            Assert.AreEqual(data, value);
        }

        [Test]
        public void Switch_Off()
        {
            // GIVEN
            SwitchNode node = new(this.graphControllerMock.Object);
            bool triggered = false;
            object value = null;
            node.Outputs[0].AddValueOutputListener((o) =>
            {
                triggered = true;
                value = o;
            });
            node.Inputs[0].Trigger(false);
            object data = new string("Test");

            // WHEN
            node.Inputs[1].Trigger(data);

            // THEN
            Assert.IsFalse(triggered);
            Assert.IsNull(value);
        }

        [Test]
        public void Switch_Toggle()
        {
            // GIVEN
            SwitchNode node = new(this.graphControllerMock.Object);
            bool triggered = false;
            object value = null;
            node.Outputs[0].AddValueOutputListener((o) =>
            {
                triggered = true;
                value = o;
            });
            object data = new string("Test");

            // WHEN
            for (int i = 0; i < 3; i++)
            {
                triggered = false;
                value = null;
                node.Inputs[0].Trigger(true);
                node.Inputs[1].Trigger(null);
                node.Inputs[1].Trigger(data);

                Assert.IsTrue(triggered);
                Assert.AreEqual(data, value);

                triggered = false;
                value = null;
                node.Inputs[0].Trigger(false);
                node.Inputs[1].Trigger(null);
                node.Inputs[1].Trigger(data);

                Assert.IsFalse(triggered);
                Assert.IsNull(value);
            }
        }
    }
}