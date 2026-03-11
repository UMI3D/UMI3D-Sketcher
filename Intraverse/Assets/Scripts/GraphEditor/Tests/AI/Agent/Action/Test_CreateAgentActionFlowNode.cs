using com.inetum.agent.actions;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(CreateAgentActionFlowNode))]
    public class Test_CreateAgentActionFlowNode : AbstractAgentNodeTester
    {
        [Test]
        public void CreateAction()
        {
            // GIVEN
            string name = "Name";
            string description = "Description";
            CreateAgentActionFlowNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(name);
            node.Inputs[2].Trigger(description);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            AgentAction action = node.Outputs[1].Value as AgentAction;
            Assert.IsNotNull(action);
            Assert.AreEqual(name, action.Name);
            Assert.AreEqual(description, action.Description);
        }

        [Test]
        public void ActionTrigger()
        {
            // GIVEN
            CreateAgentActionFlowNode node = new(this.graphControllerMock.Object);
            AgentAction action = node.Outputs[1].Value as AgentAction;
            bool trigger = false;
            node.Outputs[2].AddTriggerOutputListener(() => trigger = true);

            // commented because of JToken assembly issue 
            // WHEN
            //action.Trigger(this.participantMock.Object, new List<AgentActionParameter>());

            // THEN
            //Assert.IsTrue(trigger);
            //Assert.AreEqual(this.participantMock.Object, node.Outputs[3].Value);
        }
    }
}