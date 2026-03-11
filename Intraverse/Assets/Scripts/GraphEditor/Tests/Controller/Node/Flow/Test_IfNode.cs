using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Flow
{
    [TestOf(typeof(IfNode))]
    public class Test_IfNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            IfNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public void Execute_ConditionTrue()
        {
            // GIVEN 
            IfNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(true);
            bool output1Triggered = false, output2Triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => output1Triggered = true);
            node.Outputs[1].AddTriggerOutputListener(() => output2Triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(output1Triggered);
            Assert.IsFalse(output2Triggered);
        }

        [Test]
        public void Execute_ConditionFalse()
        {
            // GIVEN 
            IfNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(false);
            bool output1Triggered = false, output2Triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => output1Triggered = true);
            node.Outputs[1].AddTriggerOutputListener(() => output2Triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(output2Triggered);
            Assert.IsFalse(output1Triggered);
        }

        [Test]
        public void Execute_ConditionObject()
        {
            // GIVEN 
            IfNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger("Test");
            bool output1Triggered = false, output2Triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => output1Triggered = true);
            node.Outputs[1].AddTriggerOutputListener(() => output2Triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(output2Triggered);
            Assert.IsFalse(output1Triggered);
        }
    }
}
