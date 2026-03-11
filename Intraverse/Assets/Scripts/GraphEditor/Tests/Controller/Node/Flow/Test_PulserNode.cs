using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Controller.Node.Flow
{
    [TestOf(typeof(PulserNode))]
    public class Test_PulserNode : AbstractNodeTester
    {
        private PulserNode node;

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
        public void SetDelay_Valid()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object);

            // WHEN
            const float delay = 2f;
            this.node.Inputs[1].Trigger(delay);

            // THEN
            Assert.AreEqual(delay, this.node.Inputs[1].Value);
        }

        [Test]
        public void SetDelay_Negative()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object);

            // WHEN
            this.node.Inputs[1].Trigger(-1);

            // THEN
            Assert.Greater((float)this.node.Inputs[1].Value, 0f);
            Assert.Less((float)this.node.Inputs[1].Value, 0.1f);
        }

        [Test]
        public async Task Execute()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object);
            const float delay = .1f;
            const int nbOfPulses = 5;
            int nbTriggers = 0;
            this.node.Outputs[0].AddTriggerOutputListener(() => nbTriggers++);
            this.node.Inputs[1].Trigger(delay);

            // WHEN
            this.node.Inputs[0].Trigger(true);
            await Task.Delay(TimeSpan.FromSeconds(delay * nbOfPulses));
            this.node.Inputs[1].Trigger(false);

            // THEN
            Assert.IsTrue((nbTriggers >= nbOfPulses - 1) && (nbOfPulses <= nbOfPulses + 1));
        }

        [Test]
        public void Delete()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object);
            const float delay = .1f;
            int nbTriggers = 0;
            this.node.Outputs[0].AddTriggerOutputListener(() => nbTriggers++);
            this.node.Inputs[1].Trigger(delay);

            // WHEN
            this.node.Inputs[0].Trigger(true);
            this.node.OnDelete();

            // THEN
            Assert.IsTrue(nbTriggers <= 1);
        }
    }
}
