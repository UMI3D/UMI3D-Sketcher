using com.inetum.agent.actions;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(SetAgentActionDescriptionNode))]
    public class Test_SetAgentActionDescriptionNode : AbstractAgentNodeTester
    {
        [Test]
        public void SetDescription_ValidAction()
        {
            // GIVEN
            SetAgentActionDescriptionNode node = new(this.graphControllerMock.Object);
            AgentAction action = new();
            node.Inputs[1].Trigger(action);
            node.Inputs[2].Trigger("New Description");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("New Description", action.Description);
            Assert.AreEqual(action, node.Outputs[1].Value);
        }

        [Test]
        public void SetDescription_NullAction()
        {
            // GIVEN
            SetAgentActionDescriptionNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger("New Description");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            TestDelegate set = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(set);
            Assert.IsTrue(trigger);
            Assert.IsNull(node.Outputs[1].Value);
        }
    }
}
