using com.inetum.agent.gpt;
using Intraverse.GraphEditor.AI;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Threading;

namespace AI
{
    [TestOf(typeof(AIGPTRequestNode))]
    public class Test_AIGPTRequestNode : AbstractNodeTester
    {
        private Mock<IGPTRequestService> mockAIGPTRequestNode;

        public override void SetUp()
        {
            base.SetUp();
            this.mockAIGPTRequestNode = new();
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IGPTRequestService))).Returns(this.mockAIGPTRequestNode.Object);
        }

        #region SetPrompt

        [Test]
        public void SetSystemPrompt_ValidPrompt()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);
            string prompt = "Prompt";

            // WHEN
            node.Inputs[1].Trigger(prompt);

            // THEN
            Assert.AreEqual(prompt, node.Inputs[1].Value);
        }

        [Test]
        public void SetSystemPrompt_NullPrompt()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(null);

            // THEN
            Assert.AreEqual(null, node.Inputs[1].Value);
        }

        #endregion

        #region SetModel

        [Test]
        public void SetModel_ValidModel()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);
            string model = "llm-model";

            // WHEN
            node.Inputs[4].Trigger(model);

            // THEN
            Assert.AreEqual(model, node.Inputs[4].Value);
        }

        [Test]
        public void SetModel_FromEnumBackwardCompatibility()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[4].Trigger((int)LLMNames.LLM_Model.Gpt_4o);

            // THEN
            Assert.AreEqual(LLMNames.LLM_Model.Gpt_4o.ToString(), node.Inputs[4].Value);
            this.loggerMock.Verify(logger => logger.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region SetModel

        [Test]
        public void SetHistory_Valid()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);
            int history = 4;

            // WHEN
            node.Inputs[3].Trigger(history);

            // THEN
            Assert.AreEqual(history, node.Inputs[3].Value);
        }

        [Test]
        public void SetHistory_Negative_SetZero()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);
            int history = -4;

            // WHEN
            node.Inputs[3].Trigger(history);

            // THEN
            Assert.AreEqual(0, node.Inputs[3].Value);
        }

        #endregion

        [Test]
        public void Request_Valid_RequestSuccess()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);
            string systemPrompt = "SystemPrompt";
            node.Inputs[1].Trigger(systemPrompt);
            string prompt = "Prompt";
            node.Inputs[2].Trigger(prompt);
            string model = "llm-model";
            node.Inputs[4].Trigger(model);
            this.mockAIGPTRequestNode.Setup(service => service.RequestAsync(
                It.Is<GPTContext>(c => c.SystemMessage.Content.Equals(systemPrompt)),
                prompt,
                It.Is<IGPTRequestService.RequestParameters>(par => par.Model == model),
                It.IsAny<CancellationToken>()
            )).ReturnsAsync((true, "result"));

            bool triggerStart = false, triggerEnd = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggerStart = true);
            node.Outputs[1].AddTriggerOutputListener(() => triggerEnd = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggerStart);
            Assert.IsTrue(triggerEnd);
            Assert.AreEqual("result", node.Outputs[2].Value);
        }

        [Test]
        public void Request_Valid_RequestFail()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);
            string systemPrompt = "SystemPrompt";
            node.Inputs[1].Trigger(systemPrompt);
            string prompt = "Prompt";
            node.Inputs[2].Trigger(prompt);
            string model = "llm-model";
            node.Inputs[4].Trigger(model);
            this.mockAIGPTRequestNode.Setup(service => service.RequestAsync(
                It.Is<GPTContext>(c => c.SystemMessage.Content.Equals(systemPrompt)),
                prompt,
                It.Is<IGPTRequestService.RequestParameters>(par => par.Model == model),
                It.IsAny<CancellationToken>()
            )).ReturnsAsync((false, "error"));

            bool triggerStart = false, triggerEnd = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggerStart = true);
            node.Outputs[1].AddTriggerOutputListener(() => triggerEnd = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggerStart);
            Assert.IsTrue(triggerEnd);
            Assert.AreEqual("error", node.Outputs[2].Value);
        }

        [Test]
        public void Request_Valid_RequestRaiseException()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);
            string systemPrompt = "SystemPrompt";
            node.Inputs[1].Trigger(systemPrompt);
            string prompt = "Prompt";
            node.Inputs[2].Trigger(prompt);
            string model = "llm-model";
            node.Inputs[4].Trigger(model);
            this.mockAIGPTRequestNode.Setup(service => service.RequestAsync(
                It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>()
            )).ThrowsAsync(new System.Exception());

            bool triggerStart = false, triggerEnd = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggerStart = true);
            node.Outputs[1].AddTriggerOutputListener(() => triggerEnd = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggerStart);
            Assert.IsTrue(triggerEnd);
            Assert.AreEqual(string.Empty, node.Outputs[2].Value);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
            this.loggerMock.Verify(logger => logger.LogException(It.IsAny<System.Exception>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void Request_NullPrompt()
        {
            // GIVEN
            AIGPTRequestNode node = new(this.graphControllerMock.Object);
            string systemPrompt = "SystemPrompt";
            node.Inputs[1].Trigger(systemPrompt);
            node.Inputs[2].Trigger(null);
            string model = "llm-model";
            node.Inputs[4].Trigger(model);

            bool triggerStart = false, triggerEnd = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggerStart = true);
            node.Outputs[1].AddTriggerOutputListener(() => triggerEnd = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggerStart);
            Assert.IsTrue(triggerEnd);
            Assert.AreEqual(string.Empty, node.Outputs[2].Value);
        }
    }
}
