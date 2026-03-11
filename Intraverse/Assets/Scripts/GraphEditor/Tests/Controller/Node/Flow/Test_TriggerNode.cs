using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Flow
{
    [TestOf(typeof(TriggerNode))]
    public class Test_TriggerNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            TriggerNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public void Execute_True()
        {
            // GIVEN
            TriggerNode node = new(this.graphControllerMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(true);

            // THEN
            Assert.IsTrue(triggered);
        }

        [Test]
        public void Execute_False()
        {
            // GIVEN
            TriggerNode node = new(this.graphControllerMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(false);

            // THEN
            Assert.IsFalse(triggered);
        }

        [Test]
        public void Execute_MutlipleTimes()
        {
            // GIVEN
            TriggerNode node = new(this.graphControllerMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            for (int i = 0; i < 3; i++)
            {
                triggered = false;
                // WHEN
                node.Inputs[0].Trigger(true);

                // THEN
                Assert.IsTrue(triggered);

                triggered = false;

                // WHEN
                node.Inputs[0].Trigger(false);

                // THEN
                Assert.IsFalse(triggered);
            }
        }
    }
}
