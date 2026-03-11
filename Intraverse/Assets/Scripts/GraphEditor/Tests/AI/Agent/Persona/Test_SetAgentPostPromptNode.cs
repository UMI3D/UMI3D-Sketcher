using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(SetAgentPostPromptNode))]
    public class Test_SetAgentPostPromptNode : AbstractAgentNodeTester
    {
        [Test]
        public void SetProperty_ValidAgent()
        {
            // GIVEN
            SetAgentPostPromptNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            node.Inputs[2].Trigger("NewPostPrompt");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.VerifySet(a => a.PostPromptInstruction = "NewPostPrompt", Times.Once);
        }

        [Test]
        public void SetProperty_AgentFromServiceProvider()
        {
            // GIVEN
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            SetAgentPostPromptNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger("NewPostPrompt");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.VerifySet(a => a.PostPromptInstruction = "NewPostPrompt", Times.Once);
        }

        [Test]
        public void SetProperty_NullAgent()
        {
            // GIVEN
            SetAgentPostPromptNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger("NewPostPrompt");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.agentMock.VerifySet(a => a.PostPromptInstruction = It.IsAny<string>(), Times.Never);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
    }
}
