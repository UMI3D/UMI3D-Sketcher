using com.inetum.agent.actions;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(GetAgentActionDataNode))]
    public class Test_GetAgentActionDataNode : AbstractAgentNodeTester
    {
        [Test]
        public void GetAction_ValidAction()
        {
            // GIVEN 
            GetAgentActionDataNode node = new(this.graphControllerMock.Object);
            AgentAction action = new() { Name = "Name", Description = "Description" };
            node.Inputs[1].Trigger(action);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("Name", node.Outputs[1].Value);
            Assert.AreEqual("Description", node.Outputs[2].Value);
        }

        [Test]
        public void GetAction_NullAction()
        {
            // GIVEN 
            GetAgentActionDataNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsTrue(string.IsNullOrEmpty(node.Outputs[1].Value as string));
            Assert.IsTrue(string.IsNullOrEmpty(node.Outputs[2].Value as string));
        }
    }
}
