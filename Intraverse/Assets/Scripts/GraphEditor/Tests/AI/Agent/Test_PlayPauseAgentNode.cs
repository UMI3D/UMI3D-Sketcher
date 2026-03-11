using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(PlayPauseAgentNode))]
    public class Test_PlayPauseAgentNode : AbstractAgentNodeTester
    {
        [Test]
        public void Play_Valid()
        {
            // GIVEN
            PlayPauseAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            //  THEN
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.Enable(), Times.Once);
        }

        [Test]
        public void Play_AgentFromServiceProvider()
        {
            // GIVEN
            PlayPauseAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            //  THEN
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.Enable(), Times.Once);
        }

        [Test]
        public void Play_NullAgent()
        {
            // GIVEN
            PlayPauseAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(null);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            //  THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(triggered);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void Pause_Valid()
        {
            // GIVEN
            PlayPauseAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[1].Trigger(null);

            //  THEN
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.Disable(), Times.Once);
        }

        [Test]
        public void Pause_AgentFromServiceProvider()
        {
            // GIVEN
            PlayPauseAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[1].Trigger(null);

            //  THEN
            Assert.IsTrue(triggered);
            this.agentMock.Verify(a => a.Disable(), Times.Once);
        }

        [Test]
        public void Pause_NullAgent()
        {
            // GIVEN
            PlayPauseAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(null);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            TestDelegate action = () => node.Inputs[1].Trigger(null);

            //  THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(triggered);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
    }
}
