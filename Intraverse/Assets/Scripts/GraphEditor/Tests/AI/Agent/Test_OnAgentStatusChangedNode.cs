using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(OnAgentStatusChangedNode))]
    public class Test_OnAgentStatusChangedNode : AbstractAgentNodeTester
    {
        [Test]
        public void ListenConversationStarted_AgentSet()
        {
            // GIVEN 
            OnAgentStatusChangedNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            bool onConversationStarted = false;
            node.Outputs[0].AddTriggerOutputListener(() => onConversationStarted = true);

            // WHEN
            this.agentMock.Raise(a => a.OnEnabled += null);

            // THEN
            Assert.IsTrue(onConversationStarted);
        }

        [Test]
        public void ListenConversationPaused_AgentSet()
        {
            // GIVEN 
            OnAgentStatusChangedNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            bool onConversationPaused = false;
            node.Outputs[1].AddTriggerOutputListener(() => onConversationPaused = true);

            // WHEN
            this.agentMock.Raise(a => a.OnDisabled += null);

            // THEN
            Assert.IsTrue(onConversationPaused);
        }

        [Test]
        public void Listen_AgentSetFromServiceProvider()
        {
            // GIVEN 
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            OnAgentStatusChangedNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(null);
            bool onConversationStarted = false, onConversationPaused = false;
            node.Outputs[0].AddTriggerOutputListener(() => onConversationStarted = true);
            node.Outputs[1].AddTriggerOutputListener(() => onConversationPaused = true);

            // WHEN
            this.agentMock.Raise(a => a.OnEnabled += null);
            this.agentMock.Raise(a => a.OnDisabled += null);

            // THEN
            Assert.IsTrue(onConversationStarted);
            Assert.IsTrue(onConversationPaused);
        }

        [Test]
        public void SetNullAgent()
        {
            // GIVEN 
            OnAgentStatusChangedNode node = new(this.graphControllerMock.Object);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(this.agentMock.Object);

            // THEN
            Assert.DoesNotThrow(action);
        }

        [Test]
        public void SetNewAgent_ThenStopListeningToPreviousAgent()
        {
            // GIVEN 
            OnAgentStatusChangedNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            Mock<IAgent> newAgentMock = new();
            node.Inputs[0].Trigger(newAgentMock.Object);
            bool onConversationStarted = false;
            bool onConversationPaused = false;
            node.Outputs[0].AddTriggerOutputListener(() => onConversationStarted = true);
            node.Outputs[1].AddTriggerOutputListener(() => onConversationPaused = true);

            // WHEN
            this.agentMock.Raise(a => a.OnEnabled += null);

            // THEN
            Assert.IsFalse(onConversationStarted);
            Assert.IsFalse(onConversationPaused);
        }

        [Test]
        public void Delete()
        {
            // GIVEN 
            OnAgentStatusChangedNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            bool onConversationStarted = false;
            bool onConversationPaused = false;
            node.Outputs[0].AddTriggerOutputListener(() => onConversationStarted = true);
            node.Outputs[1].AddTriggerOutputListener(() => onConversationPaused = true);
            node.OnDelete();

            // WHEN
            this.agentMock.Raise(a => a.OnEnabled += null);

            // THEN
            Assert.IsFalse(onConversationStarted);
            Assert.IsFalse(onConversationPaused);
        }
    }
}

