using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Controller.Node.Flow
{
    [TestOf(typeof(TimerNode))]
    public class Test_TimerNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            TimerNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public async Task Time_ValidCountdown()
        {
            // GIVEN
            float countdown = .7f;
            TimerNode node = new(this.graphControllerMock.Object);
            node.Inputs[3].Trigger(countdown);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(triggered);
            await Task.Delay(TimeSpan.FromSeconds(countdown / 2f));
            Assert.IsFalse(triggered);
            await Task.Delay(TimeSpan.FromSeconds(countdown));
            Assert.IsTrue(triggered);
        }

        [Test]
        public async Task Time_NegativeCountdown()
        {
            // GIVEN
            float countdown = -1f;
            TimerNode node = new(this.graphControllerMock.Object);
            node.Inputs[3].Trigger(countdown);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);
            await Task.Yield();
            await Task.Yield();

            // THEN
            Assert.AreEqual(0f, node.Inputs[3].Value);
            Assert.IsTrue(triggered);
        }

        [Test]
        public async Task Time_Play_Pause_Reset_Play()
        {
            // GIVEN
            float countdown = .2f;
            TimerNode node = new(this.graphControllerMock.Object);
            node.Inputs[3].Trigger(countdown);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null); // Play
            Assert.IsFalse(triggered);

            await Task.Delay(TimeSpan.FromSeconds(countdown / 2f));
            Assert.IsFalse(triggered);

            node.Inputs[1].Trigger(null); // Pause
            await Task.Delay(TimeSpan.FromSeconds(countdown));
            Assert.IsFalse(triggered);

            node.Inputs[2].Trigger(null); // Reset
            node.Inputs[0].Trigger(null); // Play
            await Task.Delay(TimeSpan.FromSeconds(countdown / 2f));
            Assert.IsFalse(triggered);

            await Task.Delay(TimeSpan.FromSeconds(3 * countdown));
            Assert.IsTrue(triggered);
        }
    }
}