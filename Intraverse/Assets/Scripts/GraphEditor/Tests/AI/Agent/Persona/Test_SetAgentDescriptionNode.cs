using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(SetAgentDescriptionNode))]
    public class Test_SetAgentDescriptionNode : AbstractAgentNodeTester
    {
        [Test]
        public void SetProperty_ValidAgent()
        {
            // GIVEN
            SetAgentDescriptionNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            node.Inputs[2].Trigger("NewDescription");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("NewDescription", this.persona.Description);
        }

        [Test]
        public void SetProperty_AgentFromServiceProvider()
        {
            // GIVEN
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            SetAgentDescriptionNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger("NewDescription");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("NewDescription", this.persona.Description);
        }

        [Test]
        public void SetProperty_NullAgent()
        {
            // GIVEN
            SetAgentDescriptionNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger("NewDescription");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
    }
}
