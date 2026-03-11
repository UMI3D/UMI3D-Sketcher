using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.AI.RAG;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AI.RAG
{
    [TestFixture, TestOf(typeof(AddKnowledgeNode))]
    public class Test_AddKnowledgeNode : AbstractNodeTester
    {
        private Mock<IKnowledgeBase> kbMock;

        public override void SetUp()
        {
            base.SetUp();
            this.kbMock = new Mock<IKnowledgeBase>(MockBehavior.Strict);
        }

        #region OnTrigger
        /// <summary>
        /// GIVEN a valid knowledge base and a non-empty list of knowledge pieces with vectorize=true,
        /// WHEN the trigger input is fired,
        /// THEN AddKnowledge should be invoked once and the output trigger should fire.
        /// </summary>
        [Test]
        public void OnTrigger_ValidInputs_VectorizeTrue_AddsKnowledge()
        {
            // GIVEN
            AddKnowledgeNode node = new(this.graphControllerMock.Object);
            IEnumerable<IKnowledgePiece> pieces = new List<IKnowledgePiece>
            {
                CreateKnowledgePiece("t1"),
                CreateKnowledgePiece("t2")
            };
            this.kbMock
                .Setup(k => k.AddKnowledge(It.Is<IEnumerable<IKnowledgePiece>>(l => l.Count() == 2), It.Is<bool>(v => v == true), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            node.Inputs[1].Trigger(this.kbMock.Object); // KB
            node.Inputs[2].Trigger(pieces);             // Knowledge list
            node.Inputs[3].Trigger(true);               // Vectorize

            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTriggered);
            this.kbMock.Verify(k => k.AddKnowledge(It.IsAny<IEnumerable<IKnowledgePiece>>(), true, It.IsAny<CancellationToken>()), Times.Once);
        }

        /// <summary>
        /// GIVEN a valid knowledge base and a non-empty list of knowledge pieces with vectorize=false,
        /// WHEN the trigger input is fired,
        /// THEN AddKnowledge should be invoked with vectorize=false and the output trigger should fire.
        /// </summary>
        [Test]
        public void OnTrigger_ValidInputs_VectorizeFalse_AddsKnowledge()
        {
            // GIVEN
            AddKnowledgeNode node = new(this.graphControllerMock.Object);
            IEnumerable<IKnowledgePiece> pieces = new List<IKnowledgePiece>
            {
                CreateKnowledgePiece("t1")
            };
            this.kbMock
                .Setup(k => k.AddKnowledge(It.Is<IEnumerable<IKnowledgePiece>>(l => l.Count() == 1), It.Is<bool>(v => v == false), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            node.Inputs[1].Trigger(this.kbMock.Object); // KB
            node.Inputs[2].Trigger(pieces);             // Knowledge list
            node.Inputs[3].Trigger(false);              // Vectorize

            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTriggered);
            this.kbMock.Verify(k => k.AddKnowledge(It.IsAny<IEnumerable<IKnowledgePiece>>(), false, It.IsAny<CancellationToken>()), Times.Once);
        }

        /// <summary>
        /// GIVEN a null knowledge base and valid knowledge list,
        /// WHEN the trigger input is fired,
        /// THEN AddKnowledge should NOT be invoked but the output trigger should still fire.
        /// </summary>
        [Test]
        public void OnTrigger_NullKnowledgeBase_DoesNotInvokeAdd()
        {
            // GIVEN
            AddKnowledgeNode node = new(this.graphControllerMock.Object);
            IEnumerable<IKnowledgePiece> pieces = new List<IKnowledgePiece> { CreateKnowledgePiece("t1") };
            node.Inputs[2].Trigger(pieces);
            node.Inputs[3].Trigger(true);
            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTriggered);
            this.kbMock.Verify(k => k.AddKnowledge(It.IsAny<IEnumerable<IKnowledgePiece>>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>
        /// GIVEN a valid knowledge base but null knowledge list,
        /// WHEN the trigger input is fired,
        /// THEN AddKnowledge should NOT be invoked but the output trigger should still fire.
        /// </summary>
        [Test]
        public void OnTrigger_NullKnowledgeList_DoesNotInvokeAdd()
        {
            // GIVEN
            AddKnowledgeNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.kbMock.Object);
            node.Inputs[2].Trigger(null);
            node.Inputs[3].Trigger(true);
            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTriggered);
            this.kbMock.Verify(k => k.AddKnowledge(It.IsAny<IEnumerable<IKnowledgePiece>>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>
        /// GIVEN a valid knowledge base and knowledge list, but AddKnowledge throws,
        /// WHEN the trigger input is fired,
        /// THEN the output trigger should still fire and an error should be logged.
        /// </summary>
        [Test]
        public void OnTrigger_AddKnowledgeThrows_LogsErrorAndTriggers()
        {
            // GIVEN
            AddKnowledgeNode node = new(this.graphControllerMock.Object);
            IEnumerable<IKnowledgePiece> pieces = new List<IKnowledgePiece> { CreateKnowledgePiece("t1") };
            this.kbMock
                .Setup(k => k.AddKnowledge(It.IsAny<IEnumerable<IKnowledgePiece>>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .Throws(new System.Exception("fail"));

            node.Inputs[1].Trigger(this.kbMock.Object);
            node.Inputs[2].Trigger(pieces);
            node.Inputs[3].Trigger(true);

            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTriggered);
            this.loggerMock.Verify(l => l.LogError(It.Is<string>(s => s.Contains("[AddKnowledgeNode] Error adding knowledge")), It.IsAny<bool>()), Times.Once);
        }
        #endregion

        #region OnDelete
        /// <summary>
        /// GIVEN the node after a trigger (cts created),
        /// WHEN OnDelete is called,
        /// THEN subsequent trigger should still fire without throwing.
        /// </summary>
        [Test]
        public void OnDelete_AfterTrigger_AllowsFurtherTrigger()
        {
            // GIVEN
            AddKnowledgeNode node = new(this.graphControllerMock.Object);
            IEnumerable<IKnowledgePiece> pieces = new List<IKnowledgePiece> { CreateKnowledgePiece("x") };
            this.kbMock
                .Setup(k => k.AddKnowledge(It.IsAny<IEnumerable<IKnowledgePiece>>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            node.Inputs[1].Trigger(this.kbMock.Object);
            node.Inputs[2].Trigger(pieces);
            node.Inputs[3].Trigger(false);
            node.Inputs[0].Trigger(null);

            // WHEN
            node.OnDelete();

            // THEN
            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);
            node.Inputs[0].Trigger(null);
            Assert.IsTrue(outputTriggered);
        }
        #endregion

        private static IKnowledgePiece CreateKnowledgePiece(string text)
        {
            var kp = new Mock<IKnowledgePiece>();
            kp.SetupGet(k => k.Text).Returns(text);
            kp.SetupGet(k => k.EmbeddingVector).Returns((double[])null);
            return kp.Object;
        }
    }
}
