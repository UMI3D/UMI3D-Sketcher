using com.inetum.agent;
using com.inetum.agent.actions;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(OnConversationEndNode))]
    public class Test_OnConversationEndNode : AbstractAgentNodeTester
    {
        [Test]
        public void SetAgent_ListenToConversationEnd()
        {
            // GIVEN
            OnConversationEndNode node = new(this.graphControllerMock.Object);
            AgentAction conclusionAction = new();
            this.agentMock.Setup(a => a.GetConclusionAction()).Returns(conclusionAction);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[0].Trigger(this.agentMock.Object);

            // WHEN
            conclusionAction.Trigger(this.participantMock.Object);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(this.participantMock.Object, node.Outputs[1].Value);
            this.agentMock.Verify(a => a.AddAction(It.IsAny<AgentAction>()), Times.Never);
        }

        [Test]
        public void SetAgentFromServiceProvider_ListenToConversationEnd()
        {
            // GIVEN
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            OnConversationEndNode node = new(this.graphControllerMock.Object);
            AgentAction conclusionAction = new();
            this.agentMock.Setup(a => a.GetConclusionAction()).Returns(conclusionAction);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[0].Trigger(null);

            // WHEN
            conclusionAction.Trigger(this.participantMock.Object);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(this.participantMock.Object, node.Outputs[1].Value);
            this.agentMock.Verify(a => a.AddAction(It.IsAny<AgentAction>()), Times.Never);
        }

        [Test]
        public void SetAgentWithoutConclusionAction_ListenToConversationEnd()
        {
            // GIVEN
            OnConversationEndNode node = new(this.graphControllerMock.Object);
            AgentAction conclusionAction = null;
            this.agentMock.Setup(a => a.AddAction(It.IsAny<AgentAction>())).Callback((AgentAction action) => conclusionAction = action);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[0].Trigger(this.agentMock.Object);

            // WHEN
            conclusionAction.Trigger(this.participantMock.Object);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(this.participantMock.Object, node.Outputs[1].Value);
            this.agentMock.Verify(a => a.AddAction(It.IsAny<AgentAction>()), Times.Once);
        }

        [Test]
        public void SetNewAgent_StopListeningToPreviousConversationEnd()
        {
            // GIVEN
            OnConversationEndNode node = new(this.graphControllerMock.Object);
            AgentAction conclusionAction = new();
            this.agentMock.Setup(a => a.GetConclusionAction()).Returns(conclusionAction);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[0].Trigger(this.agentMock.Object);
            node.Inputs[0].Trigger(new Mock<IAgent>().Object);

            // WHEN
            conclusionAction.Trigger(this.participantMock.Object);

            // THEN
            Assert.IsFalse(trigger);
        }
    }
}
