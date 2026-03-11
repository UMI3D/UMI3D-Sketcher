using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Flow
{
    [TestOf(typeof(OnValueChangedNode))]
    public class Test_OnValueChangedNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            OnValueChangedNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public void OnValueChange_NewValue()
        {
            // GIVEN
            OnValueChangedNode node = new(this.graphControllerMock.Object);
            object newValue = "Test";
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(newValue);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(newValue, node.Outputs[1].Value);
        }

        [Test]
        public void OnValueChange_SameValue()
        {
            // GIVEN
            OnValueChangedNode node = new(this.graphControllerMock.Object);
            object newValue = "Test";
            node.Inputs[0].Trigger(newValue);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(newValue);

            // THEN
            Assert.IsFalse(trigger);
        }
    }
}
