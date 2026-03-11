using com.inetum.agent.actions;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(CreateAgentActionNode))]
    public class Test_CreateAgentActionNode : AbstractAgentNodeTester
    {
        [Test]
        public void Create()
        {
            // GIVEN & WHEN
            CreateAgentActionNode node = new(this.graphControllerMock.Object);

            // THEN
            AgentAction action = node.Outputs[0].Value as AgentAction;
            Assert.IsNotNull(action);
        }

        [Test]
        public void ActionTrigger()
        {
            // GIVEN
            CreateAgentActionNode node = new(this.graphControllerMock.Object);
            AgentAction action = node.Outputs[0].Value as AgentAction;
            bool trigger = false;
            node.Outputs[1].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            action.Trigger(this.participantMock.Object);

            // THEN
            Assert.IsNotNull(action);
            Assert.IsTrue(trigger);
            Assert.AreEqual(this.participantMock.Object, node.Outputs[2].Value);
        }
    }
}
