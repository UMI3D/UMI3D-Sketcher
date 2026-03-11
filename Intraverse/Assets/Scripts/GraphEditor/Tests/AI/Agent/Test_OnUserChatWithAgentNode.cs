using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(OnUserChatWithAgentNode))]
    public class Test_OnUserChatWithAgentNode : AbstractAgentNodeTester
    {
        [Test]
        public void OnUserSpeakWithAgent_TriggerOutput()
        {
            // GIVEN
            OnUserChatWithAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            string sentence = "Hello world";
            ParticipantDiscussEventsArgs args = new()
            {
                participant = this.participantMock.Object,
                sentence = sentence,
            };
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.agentMock.Raise(a => a.OnDiscussWith += null, args);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(sentence, node.Outputs[2].Value);
            Assert.AreEqual(this.participantMock.Object, node.Outputs[3].Value);
        }

        [Test]
        public void OnUserLiveSpeakWithAgent_TriggerOutput()
        {
            // GIVEN
            OnUserChatWithAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            string sentence = "Hello world";
            ParticipantDiscussEventsArgs args = new()
            {
                participant = this.participantMock.Object,
                sentence = sentence,
            };
            bool trigger = false;
            node.Outputs[1].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.agentMock.Raise(a => a.OnLiveDiscussWith += null, args);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(sentence, node.Outputs[2].Value);
            Assert.AreEqual(this.participantMock.Object, node.Outputs[3].Value);
        }

        [Test]
        public void SetNewAgent_WhenUserWithOldAgent_DontTriggerOutput()
        {
            // GIVEN
            OnUserChatWithAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            string sentence = "Hello world";
            ParticipantDiscussEventsArgs args = new()
            {
                participant = this.participantMock.Object,
                sentence = sentence,
            };
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Outputs[1].AddTriggerOutputListener(() => trigger = true);
            Mock<IAgent> newAgentMock = new();
            node.Inputs[0].Trigger(newAgentMock.Object);

            // WHEN
            this.agentMock.Raise(a => a.OnDiscussWith += null, args);
            this.agentMock.Raise(a => a.OnLiveDiscussWith += null, args);

            // THEN
            Assert.IsFalse(trigger);
        }

        [Test]
        public void SetAgent_ThenDeleteNode()
        {
            // GIVEN
            OnUserChatWithAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(this.agentMock.Object);
            string sentence = "Hello world";
            ParticipantDiscussEventsArgs args = new()
            {
                participant = this.participantMock.Object,
                sentence = sentence,
            };
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Outputs[1].AddTriggerOutputListener(() => trigger = true);
            node.OnDelete();

            // WHEN
            this.agentMock.Raise(a => a.OnDiscussWith += null, args);
            this.agentMock.Raise(a => a.OnLiveDiscussWith += null, args);

            // THEN
            Assert.IsFalse(trigger);
        }

        [Test]
        public void SetAgentFromServiceProvider()
        {
            // GIVEN
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            OnUserChatWithAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(null);
            string sentence = "Hello world";
            ParticipantDiscussEventsArgs args = new()
            {
                participant = this.participantMock.Object,
                sentence = sentence,
            };
            int trigger = 0;
            node.Outputs[0].AddTriggerOutputListener(() => trigger++);
            node.Outputs[1].AddTriggerOutputListener(() => trigger++);

            // WHEN
            this.agentMock.Raise(a => a.OnDiscussWith += null, args);
            this.agentMock.Raise(a => a.OnLiveDiscussWith += null, args);

            // THEN
            Assert.AreEqual(2, trigger);
        }
    }
}