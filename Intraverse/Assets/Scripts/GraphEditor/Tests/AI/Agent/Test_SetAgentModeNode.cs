using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(SetAgentModeNode))]

    public class Test_SetAgentModeNode : AbstractAgentNodeTester
    {
        [Test]
        public void SetTrigger_SpeechTrue_TriggerActionsTrue()
        {
            SetTrigger(true, true);
        }

        [Test]
        public void SetTrigger_SpeechTrue_TriggerActionsFalse()
        {
            SetTrigger(true, false);
        }

        [Test]
        public void SetTrigger_SpeechFalse_TriggerActionsTrue()
        {
            SetTrigger(false, true);
        }

        [Test]
        public void SetTrigger_SpeechFalse_TriggerActionsFalse()
        {
            SetTrigger(false, false);
        }

        public void SetTrigger(bool shouldAnswer, bool triggerActions)
        {
            // GIVEN
            SetAgentModeNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            node.Inputs[2].Trigger(shouldAnswer);
            node.Inputs[3].Trigger(triggerActions);

            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTrigger);
            this.agentMock.VerifySet(a => a.ShouldAnswer = shouldAnswer, Times.Once);
            this.agentMock.VerifySet(a => a.ShouldTriggerActions = triggerActions, Times.Once);
        }

        [Test]
        public void SetTrigger_SpeechTrue_TriggerActionsTrue_AgentFromServiceProvider()
        {
            // GIVEN
            SetAgentModeNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            node.Inputs[2].Trigger(false);
            node.Inputs[3].Trigger(false);

            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTrigger);
            this.agentMock.VerifySet(a => a.ShouldAnswer = false, Times.Once);
            this.agentMock.VerifySet(a => a.ShouldTriggerActions = false, Times.Once);
        }

        [Test]
        public void SetTrigger_NullAgent()
        {
            // GIVEN
            SetAgentModeNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);

            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
            Assert.IsTrue(outputTrigger);
        }
    }
}