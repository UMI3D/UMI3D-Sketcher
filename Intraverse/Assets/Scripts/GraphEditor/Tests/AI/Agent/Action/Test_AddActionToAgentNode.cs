using com.inetum.agent;
using com.inetum.agent.actions;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(AddActionToAgentNode))]
    public class Test_AddActionToAgentNode : AbstractAgentNodeTester
    {
        [Test]
        public void Trigger_ValidAction_ValidAgent_AddsActionToAgent()
        {
            // GIVEN
            AddActionToAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new() { Name = "Action", Description = "Description" };
            node.Inputs[1].Trigger(action);
            node.Inputs[2].Trigger(this.agentMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.Verify(a => a.AddAction(action), Times.Once);
        }

        [Test]
        public void Trigger_EmptyActionName_Valid_Agent_DontAddActionToAgent()
        {
            // GIVEN
            AddActionToAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new() { Name = "", Description = "Description" };
            node.Inputs[1].Trigger(action);
            node.Inputs[2].Trigger(this.agentMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger); this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), false), Times.Once);
            this.agentMock.Verify(a => a.AddAction(It.IsAny<AgentAction>()), Times.Never);
        }

        [Test]
        public void Trigger_EmptyActionDescription_Valid_Agent_DontAddActionToAgent()
        {
            // GIVEN
            AddActionToAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new() { Name = "Name", Description = "" };
            node.Inputs[1].Trigger(action);
            node.Inputs[2].Trigger(this.agentMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger); this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), false), Times.Once);
            this.agentMock.Verify(a => a.AddAction(It.IsAny<AgentAction>()), Times.Never);
        }

        [Test]
        public void Trigger_ValidAction_AgentFromServiceProvider_AddsActionToAgent()
        {
            // GIVEN
            AddActionToAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new() { Name = "Action", Description = "Description" };
            node.Inputs[1].Trigger(action);
            node.Inputs[2].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.Verify(a => a.AddAction(action), Times.Once);
        }

        [Test]
        public void Trigger_NullActionAndValidAgent_DoesNotAddActionToAgent()
        {
            // GIVEN
            AddActionToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(this.agentMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), false), Times.Once);
            this.agentMock.Verify(a => a.AddAction(It.IsAny<AgentAction>()), Times.Never);
        }

        [Test]
        public void Trigger_ValidActionAndNullAgent_DoesNotAddActionToAgent()
        {
            // GIVEN
            AddActionToAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new();
            node.Inputs[1].Trigger(action);
            node.Inputs[2].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.Verify(a => a.AddAction(It.IsAny<AgentAction>()), Times.Never);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            AddActionToAgentNode node = new(this.graphControllerMock.Object);
            AgentAction action = new();
            node.Inputs[1].Trigger(action);
            node.Inputs[2].Trigger(this.agentMock.Object);

            // WHEN
            node.OnDelete();

            // THEN
            this.agentMock.Verify(a => a.RemoveAction(action), Times.Once);
        }
    }
}