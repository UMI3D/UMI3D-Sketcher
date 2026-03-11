using com.inetum.agent;
using com.inetum.agent.conversation;
using com.inetum.agent.gpt;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading;

namespace AI.Agent
{
    [TestOf(typeof(ForceAgentTalkNode))]
    public class Test_ForceAgentTalkNode : AbstractAgentNodeTester
    {
        private Mock<IGPTRequestService> requestServiceMock;

        public override void SetUp()
        {
            base.SetUp();
            this.requestServiceMock = new Mock<IGPTRequestService>();
            this.agentMock.Setup(a => a.AddMessageToQueue(It.IsAny<string>(), It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<Action>())).Callback((string message, IEnumerable<IConversationFile> files, Action action) => action());
            this.agentMock.Setup(a => a.GetHistory(It.IsAny<bool>(), It.IsAny<bool>())).Returns(new List<GPTMessage>());
        }

        private struct ExecutionResult
        {
            public bool triggered;
            public bool onTalkFinished;
            public string messageOut;
            public bool enhancementFinished;
        }

        private ExecutionResult ExecuteNode(string message, bool enhanceByAI, bool useHistory, string llmMode)
        {
            // GIVEN
            ForceAgentTalkNode node = new(this.graphControllerMock.Object, this.requestServiceMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            node.Inputs[2].Trigger(message);
            node.Inputs[3].Trigger(enhanceByAI);
            node.Inputs[4].Trigger(useHistory);
            node.Inputs[5].Trigger(llmMode);

            var res = new ExecutionResult();
            node.Outputs[0].AddTriggerOutputListener(() => res.triggered = true);
            node.Outputs[1].AddTriggerOutputListener(() => res.onTalkFinished = true);
            node.Outputs[2].AddValueOutputListener((val) => res.messageOut = (string)val);
            node.Outputs[3].AddTriggerOutputListener(() => res.enhancementFinished = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            return res;
        }

        [Test]
        public void ForceTalk_NotEnhanced_DontUseHistory()
        {
            // GIVEN & WHEN
            ExecutionResult res = ExecuteNode("Hello world", false, false, "gpt-3.5-turbo");

            // THEN
            Assert.IsTrue(res.triggered);
            Assert.IsTrue(res.onTalkFinished);
            Assert.AreEqual("Hello world", res.messageOut);
            this.agentMock.Verify(a => a.AddMessageToQueue("Hello world", It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<Action>()), Times.Once);
            this.agentMock.Verify(a => a.GetHistory(It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
            this.agentMock.Verify(a => a.AddToHistory(It.Is<GPTMessage>(m => m.Content.Equals("Hello world"))), Times.Never);
            this.requestServiceMock.Verify(r => r.RequestAsync(It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public void ForceTalk_NotEnhanced_UseHistory()
        {
            // GIVEN & WHEN
            ExecutionResult res = ExecuteNode("Hello world", false, true, "gpt-3.5-turbo");

            // THEN
            Assert.IsTrue(res.triggered);
            Assert.IsTrue(res.onTalkFinished);
            Assert.AreEqual("Hello world", res.messageOut);
            this.agentMock.Verify(a => a.AddMessageToQueue("Hello world", It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<Action>()), Times.Once);
            this.agentMock.Verify(a => a.GetHistory(It.IsAny<bool>(), It.IsAny<bool>()), Times.Never); // History is only used when enhanceByAI is true
            this.agentMock.Verify(a => a.AddToHistory(It.Is<GPTMessage>(m => m.Content.Equals("Hello world"))), Times.Never);
            this.requestServiceMock.Verify(r => r.RequestAsync(It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public void ForceTalk_EnhancedSuccess_UseHistory()
        {
            // GIVEN
            this.requestServiceMock.Setup(r => r.RequestAsync(It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>())).ReturnsAsync((true, "Enhanced message"));

            //WHEN
            ExecutionResult res = ExecuteNode("Hello world", true, true, "gpt-3.5-turbo");

            // THEN
            Assert.IsTrue(res.triggered);
            Assert.IsTrue(res.onTalkFinished);
            Assert.AreEqual("Enhanced message", res.messageOut);
            this.agentMock.Verify(a => a.AddMessageToQueue("Enhanced message", It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<Action>()), Times.Once);
            this.agentMock.Verify(a => a.GetHistory(It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
            this.agentMock.Verify(a => a.AddToHistory(It.Is<GPTMessage>(m => m.Content.Equals("Enhanced message"))), Times.Never);
            this.requestServiceMock.Verify(r => r.RequestAsync(It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void ForceTalk_EnhancedFail_UseHistory()
        {
            // GIVEN
            this.requestServiceMock.Setup(r => r.RequestAsync(It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>())).ReturnsAsync((false, "Enhanced message"));

            //WHEN
            ExecutionResult res = ExecuteNode("Hello world", true, true, "gpt-3.5-turbo");

            // THEN
            Assert.IsTrue(res.triggered);
            Assert.IsTrue(res.onTalkFinished);
            Assert.AreEqual("Hello world", res.messageOut);
            this.agentMock.Verify(a => a.AddMessageToQueue("Hello world", It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<Action>()), Times.Once);
            this.agentMock.Verify(a => a.GetHistory(It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
            this.agentMock.Verify(a => a.AddToHistory(It.Is<GPTMessage>(m => m.Content.Equals("Hello world"))), Times.Never);
            this.requestServiceMock.Verify(r => r.RequestAsync(It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>()), Times.Once);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }

        [Test]
        public void ForceTalk_Exception_UseHistory()
        {
            // GIVEN
            this.requestServiceMock.Setup(r => r.RequestAsync(It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>())).Throws<Exception>();

            //WHEN
            ExecutionResult res = ExecuteNode("Hello world", true, true, "gpt-3.5-turbo");

            // THEN
            Assert.IsTrue(res.triggered);
            Assert.IsTrue(res.onTalkFinished);
            Assert.AreEqual("Hello world", res.messageOut);
            this.agentMock.Verify(a => a.GetHistory(It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
            this.agentMock.Verify(a => a.AddToHistory(It.IsAny<GPTMessage>()), Times.Never);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
            this.loggerMock.Verify(l => l.LogException(It.IsAny<Exception>(), It.IsAny<bool>()));
        }

        [Test]
        public void ForceTalk_NotEnhanced_DontUseHistory_AgentFromProvider()
        {
            // GIVEN & WHEN
            ForceAgentTalkNode node = new(this.graphControllerMock.Object, this.requestServiceMock.Object);
            node.Inputs[1].Trigger(null);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            node.Inputs[2].Trigger("Hello world");
            node.Inputs[3].Trigger(false);
            node.Inputs[4].Trigger(false);
            node.Inputs[5].Trigger("gpt-3.5-turbo");

            var res = new ExecutionResult();
            node.Outputs[0].AddTriggerOutputListener(() => res.triggered = true);
            node.Outputs[1].AddTriggerOutputListener(() => res.onTalkFinished = true);
            node.Outputs[2].AddValueOutputListener((val) => res.messageOut = (string)val);
            node.Outputs[3].AddTriggerOutputListener(() => res.enhancementFinished = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(res.triggered);
            Assert.IsTrue(res.onTalkFinished);
            Assert.AreEqual("Hello world", res.messageOut);
            this.agentMock.Verify(a => a.AddMessageToQueue("Hello world", It.IsAny<IEnumerable<IConversationFile>>(), It.IsAny<Action>()), Times.Once);
            this.agentMock.Verify(a => a.GetHistory(It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
            this.agentMock.Verify(a => a.AddToHistory(It.Is<GPTMessage>(m => m.Content.Equals("Hello world"))), Times.Never);
            this.requestServiceMock.Verify(r => r.RequestAsync(It.IsAny<GPTContext>(),
                It.IsAny<string>(),
                It.IsAny<IGPTRequestService.RequestParameters>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
