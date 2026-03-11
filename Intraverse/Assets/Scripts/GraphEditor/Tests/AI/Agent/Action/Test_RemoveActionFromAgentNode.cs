using com.inetum.agent;
using com.inetum.agent.actions;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(RemoveActionFromAgentNode))]
    public class Test_RemoveActionFromAgentNode : AbstractAgentNodeTester
    {
        [Test]
        public void RemoveAction_ValidAgent_ValidAction()
        {
            // GIVEN
            RemoveActionFromAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new();
            node.Inputs[2].Trigger(this.agentMock.Object);
            node.Inputs[1].Trigger(action);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.Verify(a => a.RemoveAction(action), Times.Once);
        }

        [Test]
        public void RemoveAction_AgentFromServiceProvider_ValidAction()
        {
            // GIVEN
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            RemoveActionFromAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new();
            node.Inputs[2].Trigger(null);
            node.Inputs[1].Trigger(action);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.Verify(a => a.RemoveAction(action), Times.Once);
        }

        [Test]
        public void RemoveAction_NullAgent_ValidAction()
        {
            // GIVEN
            RemoveActionFromAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new();
            node.Inputs[2].Trigger(null);
            node.Inputs[1].Trigger(action);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            TestDelegate remove = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(remove);
            Assert.IsTrue(trigger);
        }

        [Test]
        public void RemoveAction_ValidAgent_NullAction()
        {
            // GIVEN
            RemoveActionFromAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(this.agentMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            TestDelegate remove = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(remove);
            Assert.IsTrue(trigger);
            this.agentMock.Verify(a => a.RemoveAction(It.IsAny<AgentAction>()), Times.Never);
        }
    }
}
