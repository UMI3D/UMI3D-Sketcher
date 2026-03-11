using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Controller.Node.Flow
{
    [TestOf(typeof(StopwatchNode))]
    public class Test_StopwatchNode : AbstractNodeTester
    {
        private StopwatchNode node;

        public override void TearDown()
        {
            base.TearDown();
            this.node.OnDelete();
        }

        [Test]
        public void DefineNode()
        {
            this.node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(this.node.Node.Tooltip);
        }

        [Test]
        public async Task Play_Pause_Reset_Play_Stop()
        {
            this.node = new(this.graphControllerMock.Object);
            bool triggered = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => triggered = true);
            float delay = 0.3f;
            float currentValue = 0f;
            float tolerance = delay * .4f;

            Assert.AreEqual(0f, this.node.Outputs[1].Value);

            this.node.Inputs[0].Trigger(null); // Play
            await Task.Delay(TimeSpan.FromSeconds(delay));
            currentValue = (float)this.node.Outputs[1].Value;
            Assert.IsTrue(MathF.Abs(currentValue - delay) < tolerance);

            this.node.Inputs[1].Trigger(null); // Pause
            await Task.Delay(TimeSpan.FromSeconds(delay));
            Assert.AreEqual(currentValue, (float)this.node.Outputs[1].Value);

            this.node.Inputs[3].Trigger(null); // Reset
            Assert.AreEqual(0f, (float)this.node.Outputs[1].Value);

            this.node.Inputs[0].Trigger(null); // Play
            await Task.Delay(TimeSpan.FromSeconds(delay));
            Assert.IsFalse(triggered);

            this.node.Inputs[2].Trigger(null); // Stop
            Assert.IsTrue(triggered);
            currentValue = (float)this.node.Outputs[1].Value;
            Assert.IsTrue(MathF.Abs(currentValue - delay) < tolerance);
        }

        [Test]
        public async Task Delete()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object);
            int triggers = 0;
            this.node.Outputs[0].AddTriggerOutputListener(() => triggers++);
            this.node.Inputs[0].Trigger(null); // Play

            // WHEN
            this.node.OnDelete();
            await Task.Delay(TimeSpan.FromSeconds(.3f));

            // THEN
            Assert.IsTrue(triggers <= 1);
        }
    }
}
