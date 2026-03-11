using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(SetAgentPersonaNode))]
    public class Test_SetAgentPersonaNode : AbstractAgentNodeTester
    {
        [Test]
        public void SetProperty_ValidAgent()
        {
            // GIVEN
            SetAgentPersonaNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            node.Inputs[2].Trigger("NewDescription");
            node.Inputs[3].Trigger("NewSituation");
            node.Inputs[4].Trigger("NewBehavior");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("NewDescription", this.persona.Description);
            Assert.AreEqual("NewSituation", this.persona.Situation);
            Assert.AreEqual("NewBehavior", this.persona.Behaviour);
        }

        [Test]
        public void SetProperty_AgentFromServiceProvider()
        {
            // GIVEN
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            SetAgentPersonaNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger("NewDescription");
            node.Inputs[3].Trigger("NewSituation");
            node.Inputs[4].Trigger("NewBehavior");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("NewDescription", this.persona.Description);
            Assert.AreEqual("NewSituation", this.persona.Situation);
            Assert.AreEqual("NewBehavior", this.persona.Behaviour);
        }

        [Test]
        public void SetProperty_NullAgent()
        {
            // GIVEN
            SetAgentPersonaNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger("NewDescription");
            node.Inputs[3].Trigger("NewSituation");
            node.Inputs[4].Trigger("NewBehavior");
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
