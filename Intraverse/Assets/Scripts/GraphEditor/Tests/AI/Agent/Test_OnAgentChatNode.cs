using com.inetum.agent;
using com.inetum.agent.conversation;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(OnAgentChatNode))]
    public class Test_OnAgentChatNode : AbstractAgentNodeTester
    {
        [Test]
        public void OnAgentStartTelling_TriggerOutput()
        {
            // GIVEN 
            OnAgentChatNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            string sentence = "Hello world !";
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            this.agentMock.Raise(a => a.OnStartTelling += null, sentence);

            // THEN
            Assert.IsTrue(triggered);
            Assert.AreEqual(sentence, node.Outputs[5].Value);
        }

        [Test]
        public void OnAgentStartAnswering_TriggerOutput()
        {
            // GIVEN 
            OnAgentChatNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[1].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            this.agentMock.Raise(a => a.OnStartAnswering += null, new AgentAnswer(new(), this.participantMock.Object));

            // THEN
            Assert.IsTrue(triggered);
        }

        [Test]
        public void OnAgentStopAnswering_TriggerOutput()
        {
            // GIVEN 
            OnAgentChatNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[3].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            this.agentMock.Raise(a => a.OnStopAnswering += null, new AgentAnswer(new(), this.participantMock.Object));

            // THEN
            Assert.IsTrue(triggered);
        }

        [Test]
        public void OnAgentInterrupted_TriggerOutput()
        {
            // GIVEN 
            OnAgentChatNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[4].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            this.agentMock.Raise(a => a.OnInterrupt += null);

            // THEN
            Assert.IsTrue(triggered);
        }

        [Test]
        public void ListenToAgentFromProvider()
        {
            // GIVEN
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            OnAgentChatNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(null);
            int triggered = 0;
            node.Outputs[0].AddTriggerOutputListener(() => triggered++);
            node.Outputs[1].AddTriggerOutputListener(() => triggered++);
            node.Outputs[2].AddTriggerOutputListener(() => triggered++);
            node.Outputs[3].AddTriggerOutputListener(() => triggered++);
            node.Outputs[4].AddTriggerOutputListener(() => triggered++);

            // WHEN
            this.agentMock.Raise(a => a.OnStartTelling += null, "");
            this.agentMock.Raise(a => a.OnStartAnswering += null, new AgentAnswer(new(), this.participantMock.Object));
            this.agentMock.Raise(a => a.OnStopTelling += null, "");
            this.agentMock.Raise(a => a.OnStopAnswering += null, new AgentAnswer(new(), this.participantMock.Object));
            this.agentMock.Raise(a => a.OnInterrupt += null);

            // THEN
            Assert.AreEqual(5, triggered);
        }

        [Test]
        public void SetNewAgent_UnsubscribeOldAgentEvents()
        {
            // GIVEN 
            OnAgentChatNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);
            node.Outputs[1].AddTriggerOutputListener(() => triggered = true);
            node.Outputs[2].AddTriggerOutputListener(() => triggered = true);
            node.Outputs[3].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(new Mock<IAgent>().Object);
            this.agentMock.Raise(a => a.OnStartTelling += null, "");
            this.agentMock.Raise(a => a.OnStartAnswering += null, new AgentAnswer(new(), this.participantMock.Object));
            this.agentMock.Raise(a => a.OnStopAnswering += null, new AgentAnswer(new(), this.participantMock.Object));
            this.agentMock.Raise(a => a.OnInterrupt += null);

            // THEN
            Assert.IsFalse(triggered);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN 
            OnAgentChatNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);
            node.Outputs[1].AddTriggerOutputListener(() => triggered = true);
            node.Outputs[2].AddTriggerOutputListener(() => triggered = true);
            node.Outputs[3].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.OnDelete();
            this.agentMock.Raise(a => a.OnStartTelling += null, "");
            this.agentMock.Raise(a => a.OnStartAnswering += null, new AgentAnswer(new(), this.participantMock.Object));
            this.agentMock.Raise(a => a.OnStopAnswering += null, new AgentAnswer(new(), this.participantMock.Object));
            this.agentMock.Raise(a => a.OnInterrupt += null);

            // THEN
            Assert.IsFalse(triggered);
        }
    }
}
