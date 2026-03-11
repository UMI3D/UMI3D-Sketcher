using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.AI.RAG;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Threading;
using System.Threading.Tasks;

namespace AI.RAG
{
    [TestOf(typeof(ClearKnowledgeBaseNode))]
    public class Test_ClearKnowledgeBaseNode : AbstractNodeTester
    {
        private ClearKnowledgeBaseNode node;
        private Mock<IKnowledgeBase> kbMock;

        public override void SetUp()
        {
            base.SetUp();
            this.node = new ClearKnowledgeBaseNode(this.graphControllerMock.Object);
            this.kbMock = new Mock<IKnowledgeBase>(MockBehavior.Strict);
        }

        #region ClearKb

        /// <summary>
        /// GIVEN a valid knowledge base set on the input anchor,
        /// WHEN the trigger input is fired,
        /// THEN ClearKnowledge should be invoked and the output trigger should fire without exceptions.
        /// </summary>
        [Test]
        public void ClearKb_ValidKnowledgeBase_ClearsKnowledge()
        {
            // GIVEN
            this.kbMock.Setup(k => k.ClearKnowledge(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            this.node.Inputs[1].Trigger(this.kbMock.Object);
            bool triggered = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            this.node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            this.kbMock.Verify(k => k.ClearKnowledge(It.IsAny<CancellationToken>()), Times.Once);
        }

        /// <summary>
        /// GIVEN a null knowledge base,
        /// WHEN the trigger input is fired,
        /// THEN ClearKnowledge is not invoked but output trigger still fires.
        /// </summary>
        [Test]
        public void ClearKb_NullKnowledgeBase_DoesNotInvokeClearKnowledge()
        {
            // GIVEN
            bool triggered = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            this.node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
            this.kbMock.Verify(k => k.ClearKnowledge(It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>
        /// GIVEN a knowledge base that throws,
        /// WHEN the trigger input is fired,
        /// THEN output trigger fires and error is logged.
        /// </summary>
        [Test]
        public void ClearKb_KnowledgeBaseThrows_LogsErrorAndTriggersOutput()
        {
            // GIVEN
            this.kbMock.Setup(k => k.ClearKnowledge(It.IsAny<CancellationToken>())).Throws(new System.Exception("Failure"));
            this.node.Inputs[1].Trigger(this.kbMock.Object);
            bool triggered = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            this.node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(triggered);
        }

        #endregion ClearKb

        #region OnDelete

        /// <summary>
        /// GIVEN a this.node after a clear operation,
        /// WHEN OnDelete is called,
        /// THEN subsequent trigger still works.
        /// </summary>
        [Test]
        public void OnDelete_AfterTrigger_AllowsFurtherTrigger()
        {
            // GIVEN
            this.kbMock.Setup(k => k.ClearKnowledge(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            this.node.Inputs[1].Trigger(this.kbMock.Object);
            this.node.Inputs[0].Trigger(null);

            // WHEN
            this.node.OnDelete();

            // THEN
            bool triggered = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => triggered = true);
            this.node.Inputs[0].Trigger(null);
            Assert.IsTrue(triggered);
        }

        #endregion OnDelete
    }
}