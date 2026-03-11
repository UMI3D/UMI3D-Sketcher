using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Flow
{
    [TestOf(typeof(TriggerToBoolean))]
    public class Test_TriggerToBoolean : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            TriggerToBoolean node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public void Trigger_True()
        {
            // GIVEN
            TriggerToBoolean node = new(this.graphControllerMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            Assert.IsTrue((bool)node.Outputs[1].Value);
            Assert.IsTrue(triggered);
        }

        [Test]
        public void Trigger_False()
        {
            // GIVEN
            TriggerToBoolean node = new(this.graphControllerMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[1].Trigger(null);

            Assert.IsFalse((bool)node.Outputs[1].Value);
            Assert.IsTrue(triggered);
        }
    }
}
