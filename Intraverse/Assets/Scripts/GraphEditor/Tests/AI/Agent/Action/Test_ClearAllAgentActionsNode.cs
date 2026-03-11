using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(ClearAllAgentActionsNode))]
    public class Test_ClearAllAgentActionsNode : AbstractAgentNodeTester
    {
        [Test]
        public void Clear_ValidAgent()
        {
            // GIVEN
            ClearAllAgentActionsNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.Verify(a => a.ClearActions(), Times.Once);
        }

        [Test]
        public void Clear_AgentFromServiceProvider()
        {
            // GIVEN
            ClearAllAgentActionsNode node = new(this.graphControllerMock.Object);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.Verify(a => a.ClearActions(), Times.Once);
        }

        [Test]
        public void Clear_NullAgent()
        {
            // GIVEN
            ClearAllAgentActionsNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
        }
    }
}