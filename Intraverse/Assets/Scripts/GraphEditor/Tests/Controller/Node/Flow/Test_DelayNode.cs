using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Controller.Node.Flow
{
    [TestOf(typeof(DelayNode))]
    public class Test_DelayNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            DelayNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public async Task Execute_ValidDelay()
        {
            // GIVEN 
            DelayNode node = new(this.graphControllerMock.Object);
            float delay = 0.3f;
            node.Inputs[1].Trigger(delay);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            await Task.Delay(TimeSpan.FromSeconds(delay / 2f));
            Assert.IsFalse(trigger);
            await Task.Delay(TimeSpan.FromSeconds(delay));
            Assert.IsTrue(trigger);
        }

        [Test]
        public void Execute_NegativeDelay()
        {
            // GIVEN 
            DelayNode node = new(this.graphControllerMock.Object);
            float delay = -1;
            node.Inputs[1].Trigger(delay);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(0, node.Inputs[1].Value);
            Assert.IsTrue(trigger);
        }
    }
}
