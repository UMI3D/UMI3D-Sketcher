using com.inetum.agent.gpt;
using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.AI.RAG;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace AI.RAG
{
    [TestFixture, TestOf(typeof(CreateInMemoryKnowledgeBaseNode))]
    public class Test_CreateInMemoryKnowledgeBaseNode : AbstractNodeTester
    {
        private Mock<ILLMEmbeddingService> embeddingServiceMock;
        private Mock<com.inetum.agent.utils.logging.ILogger> loggerMockLocal;

        public override void SetUp()
        {
            base.SetUp();
            this.embeddingServiceMock = new Mock<ILLMEmbeddingService>(MockBehavior.Strict);
            this.loggerMockLocal = new Mock<com.inetum.agent.utils.logging.ILogger>(MockBehavior.Strict);
            this.serviceProviderMock
                .Setup(sp => sp.GetService(typeof(ILLMEmbeddingService)))
                .Returns(this.embeddingServiceMock.Object);
            this.serviceProviderMock
                .Setup(sp => sp.GetService(typeof(com.inetum.agent.utils.logging.ILogger)))
                .Returns(this.loggerMockLocal.Object);
        }

        #region DefineInputsAndOutputs
        /// <summary>
        /// GIVEN a node with a valid service provider for embedding and logger,
        /// WHEN the node is constructed,
        /// THEN it should expose one output with a non-null IInMemoryKnowledgeBase default value.
        /// </summary>
        [Test]
        public void DefineInputsAndOutputs_DefaultOutputHasKnowledgeBase()
        {
            // GIVEN
            CreateInMemoryKnowledgeBaseNode node = new(this.graphControllerMock.Object);

            // WHEN
            // Node is constructed; outputs initialized in DefineInputsAndOutputs

            // THEN
            Assert.AreEqual(1, node.Outputs.Count, "Node should have one output anchor");
            Assert.IsInstanceOf<IInMemoryKnowledgeBase>(node.Outputs[0].Value, "Output default value should be an IInMemoryKnowledgeBase");
            Assert.IsNotNull(node.Outputs[0].Value, "Knowledge base instance should not be null");
        }

        /// <summary>
        /// GIVEN a node,
        /// WHEN the output is observed and its value is retrieved,
        /// THEN it should consistently return the same in-memory KB instance type.
        /// </summary>
        [Test]
        public void DefineInputsAndOutputs_OutputReturnsConsistentType()
        {
            // GIVEN
            CreateInMemoryKnowledgeBaseNode node = new(this.graphControllerMock.Object);

            // WHEN
            object kb1 = node.Outputs[0].Value;
            object kb2 = node.Outputs[0].Value;

            // THEN
            Assert.IsInstanceOf<IInMemoryKnowledgeBase>(kb1);
            Assert.IsInstanceOf<IInMemoryKnowledgeBase>(kb2);
        }
        #endregion
    }
}
