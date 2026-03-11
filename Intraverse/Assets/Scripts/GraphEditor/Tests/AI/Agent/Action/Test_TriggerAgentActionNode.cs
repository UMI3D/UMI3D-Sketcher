using com.inetum.agent;
using com.inetum.agent.actions;
using com.inetum.agent.conversation;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(TriggerAgentActionNode))]
    public class Test_TriggerAgentActionNode : AbstractAgentNodeTester
    {
        [Test]
        public void Trigger_ValidAgent_ValidActionName_ValidParticipant()
        {
            // GIVEN
            TriggerAgentActionNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            node.Inputs[2].Trigger("Name");
            node.Inputs[3].Trigger(this.participantMock.Object);
            bool trigger = false;
            bool actionTrigger = false;
            IConversationParticipant participant = null;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            AgentAction action = new() { Name = "Name", Description = "Description" };
            action.OnActionDetected += (args) =>
            {
                actionTrigger = true;
                participant = args.participant;
            };
            this.agentMock.Setup(x => x.GetActions()).Returns(new[] { action });

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsTrue(actionTrigger);
            Assert.AreEqual(this.participantMock.Object, participant);
            Assert.AreEqual("Name", node.Outputs[1].Value);
            Assert.AreEqual("Description", node.Outputs[2].Value);
            this.loggerMock.Verify(l => l.Log(It.IsAny<string>(), false), Times.Once);
        }

        [Test]
        public void Trigger_AgentFromServiceProvider_ValidActionName_ValidParticipant()
        {
            // GIVEN
            TriggerAgentActionNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            node.Inputs[2].Trigger("Name");
            node.Inputs[3].Trigger(this.participantMock.Object);
            bool trigger = false;
            bool actionTrigger = false;
            IConversationParticipant participant = null;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            AgentAction action = new() { Name = "Name", Description = "Description" };
            action.OnActionDetected += (args) =>
            {
                actionTrigger = true;
                participant = args.participant;
            };
            this.agentMock.Setup(x => x.GetActions()).Returns(new[] { action });

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsTrue(actionTrigger);
            Assert.AreEqual(this.participantMock.Object, participant);
            Assert.AreEqual("Name", node.Outputs[1].Value);
            Assert.AreEqual("Description", node.Outputs[2].Value);
            this.loggerMock.Verify(l => l.Log(It.IsAny<string>(), false), Times.Once);
        }

        [Test]
        public void Trigger_ValidAgent_ValidActionName_NullParticipant()
        {
            // GIVEN
            TriggerAgentActionNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            node.Inputs[2].Trigger("Name");
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            bool actionTrigger = false;
            IConversationParticipant participant = null;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            AgentAction action = new() { Name = "Name", Description = "Description" };
            action.OnActionDetected += (args) =>
            {
                actionTrigger = true;
                participant = args.participant;
            };
            this.agentMock.Setup(x => x.GetActions()).Returns(new[] { action });

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsTrue(actionTrigger);
            Assert.IsNull(participant);
            Assert.AreEqual("Name", node.Outputs[1].Value);
            Assert.AreEqual("Description", node.Outputs[2].Value);
            this.loggerMock.Verify(l => l.Log(It.IsAny<string>(), false), Times.Once);
        }

        [Test]
        public void Trigger_ValidAgent_NotValidActionName_NullParticipant()
        {
            // GIVEN
            TriggerAgentActionNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            node.Inputs[2].Trigger("Name");
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            bool actionTrigger = false;
            IConversationParticipant participant = null;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            AgentAction action = new() { Name = "Different Name", Description = "Description" };
            action.OnActionDetected += (args) =>
            {
                actionTrigger = true;
                participant = args.participant;
            };
            this.agentMock.Setup(x => x.GetActions()).Returns(new[] { action });

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsFalse(actionTrigger);
            Assert.IsNull(participant);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), false), Times.Once);
            this.loggerMock.Verify(l => l.Log(It.IsAny<string>(), false), Times.Never);
        }

        [Test]
        public void Trigger_NullAgent_NotValidActionName_NullParticipant()
        {
            // GIVEN
            TriggerAgentActionNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger("Name");
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            bool actionTrigger = false;
            IConversationParticipant participant = null;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            AgentAction action = new() { Name = "Different Name", Description = "Description" };
            action.OnActionDetected += (args) =>
            {
                actionTrigger = true;
                participant = args.participant;
            };
            this.agentMock.Setup(x => x.GetActions()).Returns(new[] { action });

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsFalse(actionTrigger);
            Assert.IsNull(participant);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), false), Times.Once);
            this.loggerMock.Verify(l => l.Log(It.IsAny<string>(), false), Times.Never);
        }
    }
}
