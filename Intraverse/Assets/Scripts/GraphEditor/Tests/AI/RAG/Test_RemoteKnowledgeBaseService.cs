using com.inetum.agent.knowledge;
using Intraverse.Common.Services;
using Intraverse.Common.Services.Metadata;
using Intraverse.GraphEditor.AI.RAG;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AI.RAG
{
    [TestFixture, TestOf(typeof(RemoteKnowledgeBaseService))]
    public class RemoteKnowledgeBaseService_Test
    {
        private Mock<IMetaDataService> metadataServiceMock;
        private RemoteKnowledgeBaseService service;

        [SetUp]
        public void SetUp()
        {
            this.metadataServiceMock = new Mock<IMetaDataService>(MockBehavior.Strict);
            this.service = new RemoteKnowledgeBaseService(this.metadataServiceMock.Object);
        }

        [TearDown]
        public void TearDown()
        {
            this.metadataServiceMock.Reset();
        }

        #region AddKnowledge

        /// <summary>
        /// GIVEN a valid knowledge piece with text and embedding vector,
        /// WHEN AddKnowledge(string, IKnowledgePiece) is called,
        /// THEN it should insert metadata with the same data and vector, and not throw.
        /// </summary>
        [Test]
        public void AddKnowledge_WithValidKnowledge_InsertsMetadata()
        {
            // GIVEN
            string kbId = "kb-1";
            var knowledgeMock = new Mock<IKnowledgePiece>();
            knowledgeMock.SetupGet(k => k.Text).Returns("hello world");
            knowledgeMock.SetupGet(k => k.EmbeddingVector).Returns(new double[] { 1d, 2d, 3d });

            this.metadataServiceMock
                .Setup(m => m.InsertAddonData(kbId, It.Is<Metadata>(md => md.Data == "hello world" && md.Vector.SequenceEqual(new float[] { 1f, 2f, 3f }))))
                .ReturnsAsync(new MetadataInsertResult { Id = Guid.NewGuid().ToString() });

            // WHEN
            TestDelegate testDeleguate = () => { this.service.AddKnowledge(kbId, knowledgeMock.Object).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            this.metadataServiceMock.Verify(m => m.InsertAddonData(kbId, It.IsAny<Metadata>()), Times.Once);
        }

        /// <summary>
        /// GIVEN a knowledge piece with null EmbeddingVector,
        /// WHEN AddKnowledge(string, IKnowledgePiece) is called,
        /// THEN it should insert metadata with null vector and not throw.
        /// </summary>
        [Test]
        public void AddKnowledge_WithNullEmbeddingVector_InsertsMetadataWithNullVector()
        {
            // GIVEN
            string kbId = "kb-2";
            var knowledgeMock = new Mock<IKnowledgePiece>();
            knowledgeMock.SetupGet(k => k.Text).Returns("no vector");
            knowledgeMock.SetupGet(k => k.EmbeddingVector).Returns((double[])null);

            this.metadataServiceMock
                .Setup(m => m.InsertAddonData(kbId, It.Is<Metadata>(md => md.Data == "no vector" && md.Vector == null)))
                .ReturnsAsync(new MetadataInsertResult { Id = Guid.NewGuid().ToString() });

            // WHEN
            TestDelegate testDeleguate = () => { this.service.AddKnowledge(kbId, knowledgeMock.Object).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            this.metadataServiceMock.Verify(m => m.InsertAddonData(kbId, It.IsAny<Metadata>()), Times.Once);
        }

        /// <summary>
        /// GIVEN a null knowledge piece,
        /// WHEN AddKnowledge(string, IKnowledgePiece) is called,
        /// THEN it should throw a NullReferenceException wrapped in AggregateException.
        /// </summary>
        [Test]
        public void AddKnowledge_WithNullKnowledge_ThrowsNullReferenceException()
        {
            // GIVEN
            string kbId = "kb-3";

            // WHEN
            TestDelegate testDeleguate = () => { this.service.AddKnowledge(kbId, (IKnowledgePiece)null).Wait(); };

            // THEN
            AggregateException agg = Assert.Catch<AggregateException>(testDeleguate);
            Assert.IsInstanceOf<NullReferenceException>(agg.InnerException);
        }

        /// <summary>
        /// GIVEN a list of knowledge pieces,
        /// WHEN AddKnowledge(string, IEnumerable{IKnowledgePiece}) is called,
        /// THEN it should insert metadata for each piece and not throw.
        /// </summary>
        [Test]
        public void AddKnowledge_Multiple_WithValidList_InsertsEachMetadata()
        {
            // GIVEN
            string kbId = "kb-4";
            var pieces = new List<IKnowledgePiece>
            {
                CreateKnowledgePiece("t1", new double[]{ 1, 0 }),
                CreateKnowledgePiece("t2", new double[]{ 0.5, 0.5 }),
                CreateKnowledgePiece("t3", null)
            };

            this.metadataServiceMock
                .Setup(m => m.InsertAddonData(kbId, It.Is<Metadata>(md => md.Data == "t1" && md.Vector.SequenceEqual(new float[] { 1f, 0f }))))
                .ReturnsAsync(new MetadataInsertResult { Id = Guid.NewGuid().ToString() });
            this.metadataServiceMock
                .Setup(m => m.InsertAddonData(kbId, It.Is<Metadata>(md => md.Data == "t2" && md.Vector.SequenceEqual(new float[] { 0.5f, 0.5f }))))
                .ReturnsAsync(new MetadataInsertResult { Id = Guid.NewGuid().ToString() });
            this.metadataServiceMock
                .Setup(m => m.InsertAddonData(kbId, It.Is<Metadata>(md => md.Data == "t3" && md.Vector == null)))
                .ReturnsAsync(new MetadataInsertResult { Id = Guid.NewGuid().ToString() });

            // WHEN
            TestDelegate testDeleguate = () => { this.service.AddKnowledge(kbId, pieces).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            this.metadataServiceMock.Verify(m => m.InsertAddonData(kbId, It.IsAny<Metadata>()), Times.Exactly(3));
        }

        /// <summary>
        /// GIVEN an enumerable with a null element,
        /// WHEN AddKnowledge(string, IEnumerable{IKnowledgePiece}) is called,
        /// THEN it should throw a NullReferenceException wrapped in AggregateException.
        /// </summary>
        [Test]
        public void AddKnowledge_Multiple_WithNullElement_ThrowsNullReferenceException()
        {
            // GIVEN
            string kbId = "kb-5";
            var pieces = new List<IKnowledgePiece>
            {
                CreateKnowledgePiece("ok", new double[]{ 1 }),
                null
            };

            // WHEN
            TestDelegate testDeleguate = () => { this.service.AddKnowledge(kbId, pieces).Wait(); };

            // THEN
            AggregateException agg = Assert.Catch<AggregateException>(testDeleguate);
            Assert.IsInstanceOf<NullReferenceException>(agg.InnerException);
        }

        #endregion AddKnowledge

        #region ClearKnowledge

        /// <summary>
        /// GIVEN a knowledge base id,
        /// WHEN ClearKnowledge is called,
        /// THEN it should request DeleteAllAddonData and not throw.
        /// </summary>
        [Test]
        public void ClearKnowledge_WithValidId_CallsDeleteAllAddonData()
        {
            // GIVEN
            string kbId = "kb-clear";
            this.metadataServiceMock
                .Setup(m => m.DeleteAllAddonData(kbId, It.IsAny<MetadataAddonRequestSettings>())).ReturnsAsync(new MetadataDeleteResult());

            // WHEN
            TestDelegate testDeleguate = () => { this.service.ClearKnowledge(kbId).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            this.metadataServiceMock.Verify(m => m.DeleteAllAddonData(kbId, It.IsAny<MetadataAddonRequestSettings>()), Times.Once);
        }

        #endregion ClearKnowledge

        #region Count

        /// <summary>
        /// GIVEN a knowledge base with existing addon data,
        /// WHEN Count is called,
        /// THEN it should return the number of metadata entries.
        /// </summary>
        [Test]
        public void Count_WithExistingData_ReturnsCount()
        {
            // GIVEN
            string kbId = "kb-count";
            this.metadataServiceMock
                .Setup(m => m.GetAllAddonData(kbId, It.IsAny<MetadataAddonRequestSettings>()))
                .ReturnsAsync(new List<Metadata> { new(), new(), new() });

            // WHEN
            TestDelegate testDeleguate = () => { this.service.Count(kbId).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            int count = this.service.Count(kbId).Result;
            Assert.AreEqual(3, count);
        }

        /// <summary>
        /// GIVEN a knowledge base with null list returned by the service,
        /// WHEN Count is called,
        /// THEN it should return 0 and not throw.
        /// </summary>
        [Test]
        public void Count_WithNullList_ReturnsZero()
        {
            // GIVEN
            string kbId = "kb-count-null";
            this.metadataServiceMock
                .Setup(m => m.GetAllAddonData(kbId, null))
                .ReturnsAsync((List<Metadata>)null);

            // WHEN
            TestDelegate testDeleguate = () => { this.service.Count(kbId).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            int count = this.service.Count(kbId).Result;
            Assert.AreEqual(0, count);
        }

        #endregion Count

        #region CreateKnowledgeBase

        /// <summary>
        /// GIVEN a kb id and null vectorSize,
        /// WHEN CreateKnowledgeBase is called,
        /// THEN it should insert default metadata and delete it without initializing semantic search.
        /// </summary>
        [Test]
        public void CreateKnowledgeBase_WithoutVectorSize_InitializesWithoutSemanticSearch()
        {
            // GIVEN
            string kbId = "kb-create-1";
            string insertedId = Guid.NewGuid().ToString();
            this.metadataServiceMock
                .Setup(m => m.InsertAddonData(kbId, It.Is<Metadata>(md => md.Data == "Init text." && md.Vector == null)))
                .ReturnsAsync(new MetadataInsertResult { Id = insertedId });
            this.metadataServiceMock
                .Setup(m => m.DeleteAddonData(kbId, insertedId))
                .ReturnsAsync(new MetadataDeleteResult());

            // WHEN
            TestDelegate testDeleguate = () => { this.service.CreateKnowledgeBase(kbId, null).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            this.metadataServiceMock.Verify(m => m.InitializeSemanticSearch(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            this.metadataServiceMock.Verify(m => m.DeleteAddonData(kbId, insertedId), Times.Once);
        }

        /// <summary>
        /// GIVEN a kb id and a vectorSize,
        /// WHEN CreateKnowledgeBase is called,
        /// THEN it should insert default metadata with vector size, initialize semantic search and delete inserted metadata.
        /// </summary>
        [Test]
        public void CreateKnowledgeBase_WithVectorSize_InitializesSemanticSearch()
        {
            // GIVEN
            string kbId = "kb-create-2";
            int vectorSize = 4;
            string insertedId = Guid.NewGuid().ToString();
            this.metadataServiceMock
                .Setup(m => m.InsertAddonData(kbId, It.Is<Metadata>(md => md.Data == "Init text." && md.Vector != null && md.Vector.Length == vectorSize)))
                .ReturnsAsync(new MetadataInsertResult { Id = insertedId });
            this.metadataServiceMock
                .Setup(m => m.InitializeSemanticSearch(kbId, vectorSize))
                .ReturnsAsync(new SemanticSearchConfig());
            this.metadataServiceMock
                .Setup(m => m.DeleteAddonData(kbId, insertedId))
                .ReturnsAsync(new MetadataDeleteResult());

            // WHEN
            TestDelegate testDeleguate = () => { this.service.CreateKnowledgeBase(kbId, vectorSize).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            this.metadataServiceMock.Verify(m => m.InitializeSemanticSearch(kbId, vectorSize), Times.Once);
            this.metadataServiceMock.Verify(m => m.DeleteAddonData(kbId, insertedId), Times.Once);
        }

        #endregion CreateKnowledgeBase

        #region GetAllKnowledge

        /// <summary>
        /// GIVEN a kb with metadata entries,
        /// WHEN GetAllKnowledge is called,
        /// THEN it should map Metadata to KnowledgePiece and not throw.
        /// </summary>
        [Test]
        public void GetAllKnowledge_WithEntries_ReturnsKnowledgePieces()
        {
            // GIVEN
            string kbId = "kb-getall";
            var list = new List<Metadata>
            {
                new() { Data = "a", Vector = new float[]{ 1f, 2f } },
                new() { Data = "b", Vector = new float[]{ 3f } },
            };
            this.metadataServiceMock
                .Setup(m => m.GetAllAddonData(kbId, It.IsAny<MetadataAddonRequestSettings>()))
                .ReturnsAsync(list);

            // WHEN
            TestDelegate testDeleguate = () => { this.service.GetAllKnowledge(kbId).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            IReadOnlyList<IKnowledgePiece> result = this.service.GetAllKnowledge(kbId).Result;
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("a", result[0].Text);
            Assert.AreEqual(2, result[0].EmbeddingVector.Length);
        }

        #endregion GetAllKnowledge

        #region GetKnowledgeBase

        /// <summary>
        /// GIVEN a kb id,
        /// WHEN GetKnowledgeBase is called,
        /// THEN it should return a non-null IKnowledgeBase and not throw.
        /// </summary>
        [Test]
        public void GetKnowledgeBase_WithId_ReturnsInstance()
        {
            // GIVEN
            string kbId = "kb-gkb";

            // WHEN
            TestDelegate testDeleguate = () => { this.service.GetKnowledgeBase(kbId).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            IKnowledgeBase kb = this.service.GetKnowledgeBase(kbId).Result;
            Assert.IsNotNull(kb);
        }

        #endregion GetKnowledgeBase

        #region Search

        /// <summary>
        /// GIVEN a kb with semantic search and matching results,
        /// WHEN Search is called,
        /// THEN it should return mapped VectorSearchResult list and not throw.
        /// </summary>
        [Test]
        public void Search_WithValidParams_ReturnsResults()
        {
            // GIVEN
            string kbId = "kb-search";
            double[] query = new double[] { 0.1, 0.2 };
            int max = 2;
            float threshold = 0.3f;

            var metaResults = new List<MetadataSearchResult>
            {
                new()
                {
                    SimilarityScore = 0.9f,
                    Document = new Metadata { Data = "doc1", Vector = new float[]{ 1f, 2f } }
                },
                new()
                {
                    SimilarityScore = 0.7f,
                    Document = new Metadata { Data = "doc2", Vector = new float[]{ 3f, 4f } }
                }
            };

            this.metadataServiceMock
                .Setup(m => m.GetAddonDataBySimilarity(kbId, query, It.Is<MetadataAddonRequestBySimilaritySettings>(s => s.resultNumber == max && MathF.Abs(s.threshold.Value - threshold) < 0.0001f)))
                .ReturnsAsync(metaResults);

            // WHEN
            TestDelegate testDeleguate = () => { this.service.Search(kbId, query, max, threshold).Wait(); };

            // THEN
            Assert.DoesNotThrow(testDeleguate);
            IReadOnlyList<VectorSearchResult> results = this.service.Search(kbId, query, max, threshold).Result;
            Assert.AreEqual(2, results.Count);
            Assert.AreEqual("doc1", results[0].knowledge.Text);
            Assert.Greater(results[0].proximity, 0.0f);
        }

        #endregion Search

        private static IKnowledgePiece CreateKnowledgePiece(string text, double[] vec)
        {
            var kp = new Mock<IKnowledgePiece>();
            kp.SetupGet(k => k.Text).Returns(text);
            kp.SetupGet(k => k.EmbeddingVector).Returns(vec);
            return kp.Object;
        }
    }
}