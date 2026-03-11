using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.AI.RAG;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Threading;

namespace AI.RAG
{
    [TestFixture, TestOf(typeof(GetRemoteKnowledgeBaseNode))]
    public class Test_GetRemoteKnowledgeBaseNode : AbstractNodeTester
    {
        private Mock<IRemoteKnowledgeBaseService> remoteKbServiceMock;
        private Mock<IKnowledgeBase> kbMock;

        public override void SetUp()
        {
            base.SetUp();
            this.remoteKbServiceMock = new Mock<IRemoteKnowledgeBaseService>(MockBehavior.Strict);
            this.kbMock = new Mock<IKnowledgeBase>(MockBehavior.Strict);
            this.serviceProviderMock
                .Setup(sp => sp.GetService(typeof(IRemoteKnowledgeBaseService)))
                .Returns(this.remoteKbServiceMock.Object);
        }

        #region OnTrigger

        /// <summary>
        /// GIVEN a valid id and a remote knowledge base service returning a KB,
        /// WHEN the trigger input is fired,
        /// THEN kb output should be set, and both output triggers should fire.
        /// </summary>
        [Test]
        public void OnTrigger_ValidId_SetsKnowledgeBaseAndTriggers()
        {
            // GIVEN
            GetRemoteKnowledgeBaseNode node = new(this.graphControllerMock.Object);
            string id = "kb-123";
            node.Inputs[1].Trigger(id);
            this.remoteKbServiceMock
                .Setup(s => s.GetKnowledgeBase(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(this.kbMock.Object);

            bool kbTriggered = false, triggerOut = false;
            node.Outputs[1].AddTriggerOutputListener(() => kbTriggered = true);
            node.Outputs[0].AddTriggerOutputListener(() => triggerOut = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(kbTriggered, "KB output should notify observers");
            Assert.IsTrue(triggerOut, "Trigger output should notify observers");
            Assert.AreSame(this.kbMock.Object, node.Outputs[1].Value);
            this.remoteKbServiceMock.Verify(s => s.GetKnowledgeBase(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        /// <summary>
        /// GIVEN a remote service that throws,
        /// WHEN the trigger input is fired,
        /// THEN kb output should be null, an error is logged, and both outputs should trigger.
        /// </summary>
        [Test]
        public void OnTrigger_ServiceThrows_LogsErrorAndSetsNull()
        {
            // GIVEN
            GetRemoteKnowledgeBaseNode node = new(this.graphControllerMock.Object);
            string id = "kb-err";
            node.Inputs[1].Trigger(id);
            this.remoteKbServiceMock
                .Setup(s => s.GetKnowledgeBase(id, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("remote fail"));

            bool kbTriggered = false, triggerOut = false;
            node.Outputs[1].AddTriggerOutputListener(() => kbTriggered = true);
            node.Outputs[0].AddTriggerOutputListener(() => triggerOut = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(kbTriggered);
            Assert.IsTrue(triggerOut);
            Assert.IsNull(node.Outputs[1].Value);
            this.loggerMock.Verify(l => l.LogError(It.Is<string>(s => s.Contains("Error retrieving remote knowledge base")), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// GIVEN an empty id,
        /// WHEN the trigger input is fired,
        /// THEN service is called with the empty id and outputs still trigger.
        /// </summary>
        [Test]
        public void OnTrigger_EmptyId_StillTriggersAndCallsService()
        {
            // GIVEN
            GetRemoteKnowledgeBaseNode node = new(this.graphControllerMock.Object);
            string id = string.Empty;
            node.Inputs[1].Trigger(id);
            this.remoteKbServiceMock
                .Setup(s => s.GetKnowledgeBase(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(this.kbMock.Object);

            bool kbTriggered = false, triggerOut = false;
            node.Outputs[1].AddTriggerOutputListener(() => kbTriggered = true);
            node.Outputs[0].AddTriggerOutputListener(() => triggerOut = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(kbTriggered);
            Assert.IsTrue(triggerOut);
            Assert.AreSame(this.kbMock.Object, node.Outputs[1].Value);
            this.remoteKbServiceMock.Verify(s => s.GetKnowledgeBase(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion OnTrigger

        #region OnDelete

        /// <summary>
        /// GIVEN the node has been triggered (cts created),
        /// WHEN OnDelete is called,
        /// THEN no exception occurs and subsequent trigger still fires outputs.
        /// </summary>
        [Test]
        public void OnDelete_AfterTrigger_AllowsFurtherTrigger()
        {
            // GIVEN
            GetRemoteKnowledgeBaseNode node = new(this.graphControllerMock.Object);
            string id = "kb-ondelete";
            node.Inputs[1].Trigger(id);
            this.remoteKbServiceMock
                .Setup(s => s.GetKnowledgeBase(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(this.kbMock.Object);
            node.Inputs[0].Trigger(null);

            // WHEN
            node.OnDelete();

            // THEN
            bool kbTriggered = false, triggerOut = false;
            node.Outputs[1].AddTriggerOutputListener(() => kbTriggered = true);
            node.Outputs[0].AddTriggerOutputListener(() => triggerOut = true);
            node.Inputs[0].Trigger(null);
            Assert.IsTrue(kbTriggered);
            Assert.IsTrue(triggerOut);
        }

        #endregion OnDelete
    }
}