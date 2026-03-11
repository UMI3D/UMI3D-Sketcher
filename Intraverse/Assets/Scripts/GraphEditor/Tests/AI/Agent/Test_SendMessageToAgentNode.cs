using com.inetum.agent;
using com.inetum.agent.conversation;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace AI.Agent
{
    [TestOf(typeof(SendMessageToAgentNode))]
    public class Test_SendMessageToAgentNode : AbstractAgentNodeTester
    {
        [Test]
        public void Send_Message_ValidAgent_ValidParticipant()
        {
            // GIVEN
            SendMessageToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            string message = "hello world";
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(this.participantMock.Object);
            node.Inputs[4].Trigger(false);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.DiscussWith(this.participantMock.Object, message, It.IsAny<IEnumerable<IConversationFile>>()), Times.Never);
            this.agentMock.Verify(a => a.ReplyAsync(this.participantMock.Object, message, It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void Send_Message_AgentFromServiceProvuder_ValidParticipant()
        {
            // GIVEN
            SendMessageToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            string message = "hello world";
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(this.participantMock.Object);
            node.Inputs[4].Trigger(false);

            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.DiscussWith(this.participantMock.Object, message, It.IsAny<IEnumerable<IConversationFile>>()), Times.Never);
            this.agentMock.Verify(a => a.ReplyAsync(this.participantMock.Object, message, It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void Send_Message_ValidAgent_NullParticipant()
        {
            // GIVEN
            SendMessageToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            string message = "hello world";
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(null);
            node.Inputs[4].Trigger(false);

            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.DiscussWith(this.participantMock.Object, message, It.IsAny<IEnumerable<IConversationFile>>()), Times.Never);
            this.agentMock.Verify(a => a.ReplyAsync(It.Is<IUserConversationParticipant>(x => x.Name == "Unknown User"), message, It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void Send_Message_NullAgent_ValidParticipant()
        {
            // GIVEN
            SendMessageToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            string message = "hello world";
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(this.participantMock.Object);
            node.Inputs[4].Trigger(false);

            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.ReplyAsync(It.IsAny<IConversationParticipant>(), It.IsAny<string>(), It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<CancellationToken>()), Times.Never);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        // With chat event triggered

        [Test]
        public void Send_Message_TriggerChatEvent_ValidAgent_ValidParticipant()
        {
            // GIVEN
            SendMessageToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            string message = "hello world";
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(this.participantMock.Object);
            node.Inputs[4].Trigger(true); // trigger chat event
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.DiscussWith(this.participantMock.Object, message, It.IsAny<IEnumerable<IConversationFile>>()), Times.Once);
            this.agentMock.Verify(a => a.ReplyAsync(It.IsAny<IConversationParticipant>(), It.IsAny<string>(), It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public void Send_Message_TriggerChatEvent_AgentFromServiceProvider_ValidParticipant()
        {
            // GIVEN
            SendMessageToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            string message = "hello world";
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(this.participantMock.Object);
            node.Inputs[4].Trigger(true);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.DiscussWith(this.participantMock.Object, message, It.IsAny<IEnumerable<IConversationFile>>()), Times.Once);
            this.agentMock.Verify(a => a.ReplyAsync(It.IsAny<IConversationParticipant>(), It.IsAny<string>(), It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public void Send_Message_TriggerChatEvent_ValidAgent_NullParticipant()
        {
            // GIVEN
            SendMessageToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            string message = "hello world";
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(null);
            node.Inputs[4].Trigger(true);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.DiscussWith(It.Is<IUserConversationParticipant>(x => x.Name == "Unknown User"), message, It.IsAny<IEnumerable<IConversationFile>>()), Times.Once);
            this.agentMock.Verify(a => a.ReplyAsync(It.IsAny<IConversationParticipant>(), It.IsAny<string>(), It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public void Send_Message_TriggerChatEvent_NullAgent_ValidParticipant()
        {
            // GIVEN
            SendMessageToAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            string message = "hello world";
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(this.participantMock.Object);
            node.Inputs[4].Trigger(true);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.DiscussWith(It.IsAny<IConversationParticipant>(), It.IsAny<string>(), It.IsAny<IEnumerable<IConversationFile>>()), Times.Never);
            this.agentMock.Verify(a => a.ReplyAsync(It.IsAny<IConversationParticipant>(), It.IsAny<string>(), It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<CancellationToken>()), Times.Never);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
    }
}