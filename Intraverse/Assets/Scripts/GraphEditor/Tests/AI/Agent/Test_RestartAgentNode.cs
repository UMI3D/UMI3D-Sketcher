using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(RestartAgentNode))]

    public class Test_RestartAgentNode : AbstractAgentNodeTester
    {
        [Test]
        public void Trigger_Valid()
        {
            // GIVEN
            RestartAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);

            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTrigger);
            this.agentMock.Verify(a => a.ResetHistory(), Times.Once);
        }

        [Test]
        public void Trigger_AgentFromServiceProvider()
        {
            // GIVEN
            RestartAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);

            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTrigger);
            this.agentMock.Verify(a => a.ResetHistory(), Times.Once);
        }

        [Test]
        public void Trigger_NullAgent()
        {
            // GIVEN
            RestartAgentNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);

            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTrigger);
            this.agentMock.Verify(a => a.ResetHistory(), Times.Once);
        }
    }
}
