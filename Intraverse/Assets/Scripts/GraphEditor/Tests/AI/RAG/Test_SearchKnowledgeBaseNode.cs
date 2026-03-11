using com.inetum.agent.gpt;
using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.AI.RAG;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace AI.RAG
{
    [TestFixture, TestOf(typeof(SearchKnowledgeBaseNode))]
    public class Test_SearchKnowledgeBaseNode : AbstractNodeTester
    {
        private Mock<ILLMEmbeddingService> embeddingServiceMock;
        private Mock<IKnowledgeBase> kbMock;

        public override void SetUp()
        {
            base.SetUp();
            this.embeddingServiceMock = new Mock<ILLMEmbeddingService>(MockBehavior.Strict);
            this.kbMock = new Mock<IKnowledgeBase>(MockBehavior.Strict);
            this.serviceProviderMock
                .Setup(sp => sp.GetService(typeof(ILLMEmbeddingService)))
                .Returns(this.embeddingServiceMock.Object);
        }

        #region Search

        /// <summary>
        /// GIVEN a knowledge base, a search text and parameters,
        /// WHEN the trigger input is fired,
        /// THEN it should embed the text, call kb.Search and set results as strings while firing both start and finish triggers.
        /// </summary>
        [Test]
        public void Search_ValidInputs_ReturnsStringResultsAndTriggers()
        {
            // GIVEN
            SearchKnowledgeBaseNode node = new(this.graphControllerMock.Object);
            string text = "hello";
            int max = 2; float threshold = 0.3f;
            double[] embedded = new double[] { 0.1, 0.2 };
            var vsr = new List<VectorSearchResult>
        {
            new() { knowledge = new KnowledgePiece{ Text = "A" }, proximity = 0.9f },
            new() { knowledge = new KnowledgePiece{ Text = "B" }, proximity = 0.8f }
        };

            this.embeddingServiceMock
                .Setup(s => s.CreateVectorEmbedding(text, It.IsAny<CancellationToken>()))
                .ReturnsAsync(embedded);
            this.kbMock
                .Setup(k => k.Search(embedded, max, threshold, It.IsAny<CancellationToken>()))
                .ReturnsAsync((IReadOnlyList<VectorSearchResult>)vsr);

            node.Inputs[1].Trigger(this.kbMock.Object);   // KB
            node.Inputs[2].Trigger(text);            // Search text
            node.Inputs[3].Trigger(max);             // Max
            node.Inputs[4].Trigger(threshold);       // Threshold

            bool start = false, finish = false;
            node.Outputs[0].AddTriggerOutputListener(() => start = true);
            node.Outputs[1].AddTriggerOutputListener(() => finish = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(start, "Search start trigger should fire");
            Assert.IsTrue(finish, "Search finish trigger should fire");
            IEnumerable<string> results = node.Outputs[2].Value as IEnumerable<string>;
            Assert.IsNotNull(results);
            CollectionAssert.AreEqual(new[] { "A", "B" }, results.ToArray());
            this.embeddingServiceMock.Verify(s => s.CreateVectorEmbedding(text, It.IsAny<CancellationToken>()), Times.Once);
            this.kbMock.Verify(k => k.Search(embedded, max, threshold, It.IsAny<CancellationToken>()), Times.Once);
        }

        /// <summary>
        /// GIVEN a null KB on input,
        /// WHEN the trigger input is fired,
        /// THEN embedding is still called but search will throw NullReference and error is logged; finish trigger fires.
        /// </summary>
        [Test]
        public void Search_NullKnowledgeBase_LogsErrorAndTriggersFinish()
        {
            // GIVEN
            SearchKnowledgeBaseNode node = new(this.graphControllerMock.Object);
            string text = "x";
            this.embeddingServiceMock
                .Setup(s => s.CreateVectorEmbedding(text, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new double[] { 0.5 });
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(text);
            node.Inputs[3].Trigger(1);
            node.Inputs[4].Trigger(0.0f);
            bool start = false, finish = false;
            node.Outputs[0].AddTriggerOutputListener(() => start = true);
            node.Outputs[1].AddTriggerOutputListener(() => finish = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(start);
            Assert.IsTrue(finish);
            this.loggerMock.Verify(l => l.LogError(It.Is<string>(s => s.Contains("[SearchKnowledgeBaseNode] Error searching knowledge base")), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// GIVEN a KB but embedding service throws,
        /// WHEN the trigger input is fired,
        /// THEN an error is logged and finish trigger fires with empty enumerable results.
        /// </summary>
        [Test]
        public void Search_EmbeddingThrows_LogsErrorAndEmptyResults()
        {
            // GIVEN
            SearchKnowledgeBaseNode node = new(this.graphControllerMock.Object);
            this.embeddingServiceMock
                .Setup(s => s.CreateVectorEmbedding(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("embed fail"));
            node.Inputs[1].Trigger(this.kbMock.Object);
            node.Inputs[2].Trigger("text");
            node.Inputs[3].Trigger(1);
            node.Inputs[4].Trigger(0.0f);
            bool start = false, finish = false;
            node.Outputs[0].AddTriggerOutputListener(() => start = true);
            node.Outputs[1].AddTriggerOutputListener(() => finish = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(start);
            Assert.IsTrue(finish);
            this.loggerMock.Verify(l => l.LogError(It.Is<string>(s => s.Contains("[SearchKnowledgeBaseNode] Error searching knowledge base")), It.IsAny<bool>()), Times.Once);
            var results = node.Outputs[2].Value as IEnumerable<string>;
            Assert.IsNotNull(results);
            Assert.IsEmpty(results);
        }

        /// <summary>
        /// GIVEN embedding succeeds but kb.Search throws,
        /// WHEN the trigger input is fired,
        /// THEN an error is logged and finish trigger fires with empty enumerable results.
        /// </summary>
        [Test]
        public void Search_KbThrows_LogsErrorAndEmptyResults()
        {
            // GIVEN
            SearchKnowledgeBaseNode node = new(this.graphControllerMock.Object);
            double[] embedded = new double[] { 1.0 };
            this.embeddingServiceMock
                .Setup(s => s.CreateVectorEmbedding(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(embedded);
            this.kbMock
                .Setup(k => k.Search(embedded, It.IsAny<int>(), It.IsAny<float>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("kb fail"));
            node.Inputs[1].Trigger(this.kbMock.Object);
            node.Inputs[2].Trigger("text");
            node.Inputs[3].Trigger(1);
            node.Inputs[4].Trigger(0.0f);
            bool start = false, finish = false;
            node.Outputs[0].AddTriggerOutputListener(() => start = true);
            node.Outputs[1].AddTriggerOutputListener(() => finish = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(start);
            Assert.IsTrue(finish);
            this.loggerMock.Verify(l => l.LogError(It.Is<string>(s => s.Contains("[SearchKnowledgeBaseNode] Error searching knowledge base")), It.IsAny<bool>()), Times.Once);
            var results = node.Outputs[2].Value as IEnumerable<string>;
            Assert.IsNotNull(results);
            Assert.IsEmpty(results);
        }

        #endregion Search

        private class KnowledgePiece : IKnowledgePiece
        {
            public string Text { get; set; }
            public double[] EmbeddingVector { get; set; }
        }
    }
}