using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.AI.RAG;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading;

namespace AI.RAG
{
    [TestFixture, TestOf(typeof(CompileKnowledgeNode))]
    public class Test_CompileKnowledgeNode : AbstractNodeTester
    {
        private CompileKnowledgeNode knowledgeNode;
        private Mock<IKnowledgeBase> kbMock;

        public override void SetUp()
        {
            base.SetUp();
            this.kbMock = new Mock<IKnowledgeBase>(MockBehavior.Strict);
            this.knowledgeNode = new(this.graphControllerMock.Object);
        }

        #region OnTrigger

        /// <summary>
        /// GIVEN a knowledge base that returns two knowledge pieces,
        /// WHEN the trigger input is fired,
        /// THEN the output trigger should fire and the compiled string should contain both texts.
        /// </summary>
        [Test]
        public void OnTrigger_ValidKnowledgeBase_CompilesKnowledge()
        {
            // GIVEN
            var pieces = new List<IKnowledgePiece>
        {
            CreatePiece("alpha"),
            CreatePiece("beta")
        };
            this.kbMock.Setup(k => k.GetAllKnowledge(It.IsAny<CancellationToken>())).ReturnsAsync((IReadOnlyList<IKnowledgePiece>)pieces);
            this.knowledgeNode.Inputs[1].Trigger(this.kbMock.Object);
            bool trigger = false;
            this.knowledgeNode.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.knowledgeNode.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger, "Trigger out should fire");
            string compiled = this.knowledgeNode.Outputs[1].Value as string;
            Assert.IsNotNull(compiled);
            Assert.IsTrue(compiled.Contains("alpha"));
            Assert.IsTrue(compiled.Contains("beta"));
        }

        /// <summary>
        /// GIVEN a null knowledge base on input,
        /// WHEN the trigger input is fired,
        /// THEN the output trigger should fire and the compiled string should be empty.
        /// </summary>
        [Test]
        public void OnTrigger_NullKnowledgeBase_ReturnsEmptyString()
        {
            // GIVEN
            bool trigger = false;
            this.knowledgeNode.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.knowledgeNode.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            string compiled = this.knowledgeNode.Outputs[1].Value as string;
            Assert.IsNotNull(compiled);
            Assert.IsTrue(string.IsNullOrEmpty(compiled));
        }

        /// <summary>
        /// GIVEN a knowledge base that throws during GetAllKnowledge,
        /// WHEN the trigger input is fired,
        /// THEN the output trigger should fire and an error should be logged.
        /// </summary>
        [Test]
        public void OnTrigger_KnowledgeBaseThrows_LogsErrorAndTriggers()
        {
            // GIVEN
            this.kbMock.Setup(k => k.GetAllKnowledge(It.IsAny<CancellationToken>())).ThrowsAsync(new System.Exception("boom"));
            this.knowledgeNode.Inputs[1].Trigger(this.kbMock.Object);
            bool trigger = false;
            this.knowledgeNode.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.knowledgeNode.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.loggerMock.Verify(l => l.LogError(It.Is<string>(s => s.Contains("[CompileKnowledgeNode] Error compiling knowledge")), It.IsAny<bool>()), Times.Once);
        }

        #endregion OnTrigger

        #region OnDelete

        /// <summary>
        /// GIVEN the this.knowledgeNode after a trigger (cts created and disposed in finally),
        /// WHEN OnDelete is called,
        /// THEN no exception occurs and subsequent trigger still works.
        /// </summary>
        [Test]
        public void OnDelete_AfterTrigger_AllowsFurtherTrigger()
        {
            // GIVEN
            var pieces = new List<IKnowledgePiece> { CreatePiece("gamma") };
            this.kbMock.Setup(k => k.GetAllKnowledge(It.IsAny<CancellationToken>())).ReturnsAsync((IReadOnlyList<IKnowledgePiece>)pieces);
            this.knowledgeNode.Inputs[1].Trigger(this.kbMock.Object);
            this.knowledgeNode.Inputs[0].Trigger(null);

            // WHEN
            this.knowledgeNode.OnDelete();

            // THEN
            bool trigger = false;
            this.knowledgeNode.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.knowledgeNode.Inputs[0].Trigger(null);
            Assert.IsTrue(trigger);
            string compiled = this.knowledgeNode.Outputs[1].Value as string;
            Assert.IsTrue(compiled.Contains("gamma"));
        }

        #endregion OnDelete

        private static IKnowledgePiece CreatePiece(string text)
        {
            var kp = new Mock<IKnowledgePiece>();
            kp.SetupGet(k => k.Text).Returns(text);
            kp.SetupGet(k => k.EmbeddingVector).Returns((double[])null);
            return kp.Object;
        }
    }
}