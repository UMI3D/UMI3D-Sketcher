using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.AI.RAG;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace AI.RAG
{
    [TestOf(typeof(ConvertTextToKnowledgeNode))]
    public class Test_ConvertTextToKnowledge : AbstractNodeTester
    {
        private ConvertTextToKnowledgeNode convertTextToKnowledgeNode;

        public override void SetUp()
        {
            base.SetUp();
            this.convertTextToKnowledgeNode = new ConvertTextToKnowledgeNode(this.graphControllerMock.Object);
        }

        #region OnTrigger

        /// <summary>
        /// GIVEN valid input text,
        /// WHEN the Text input anchor is triggered,
        /// THEN Knowledge output should contain non-empty chunks and observers are triggered.
        /// </summary>
        [Test]
        public void OnTrigger_ValidInput_ReturnsKnowledgeChunks()
        {
            // GIVEN
            string text = "Hello world. This is a test text for chunking.";
            bool outputTriggered = false;
            this.convertTextToKnowledgeNode.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            this.convertTextToKnowledgeNode.Inputs[0].Trigger(text);

            // THEN
            Assert.IsTrue(outputTriggered, "Output should trigger observers");
            IEnumerable<IKnowledgePiece> value = this.convertTextToKnowledgeNode.Outputs[0].Value as IEnumerable<IKnowledgePiece>;
            Assert.IsNotNull(value, "Output value should not be null");
            Assert.IsNotEmpty(value, "Chunks should not be empty for valid text");
        }

        /// <summary>
        /// GIVEN null input,
        /// WHEN the Text input anchor is triggered with null,
        /// THEN Knowledge output should be an empty collection and observers are triggered.
        /// </summary>
        [Test]
        public void OnTrigger_NullInput_ReturnsEmptyKnowledge()
        {
            // GIVEN
            bool outputTriggered = false;
            this.convertTextToKnowledgeNode.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            this.convertTextToKnowledgeNode.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTriggered, "Output should trigger observers");
            IEnumerable<IKnowledgePiece> value = this.convertTextToKnowledgeNode.Outputs[0].Value as IEnumerable<IKnowledgePiece>;
            Assert.IsNotNull(value, "Output value should be a collection");
            Assert.IsEmpty(value, "Chunks should be empty for null input");
        }

        /// <summary>
        /// GIVEN empty string input,
        /// WHEN the Text input anchor is triggered with an empty string,
        /// THEN Knowledge output should be an empty collection and observers are triggered.
        /// </summary>
        [Test]
        public void OnTrigger_EmptyInput_ReturnsEmptyKnowledge()
        {
            // GIVEN
            bool outputTriggered = false;
            this.convertTextToKnowledgeNode.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            this.convertTextToKnowledgeNode.Inputs[0].Trigger(string.Empty);

            // THEN
            Assert.IsTrue(outputTriggered, "Output should trigger observers");
            IEnumerable<IKnowledgePiece> value = this.convertTextToKnowledgeNode.Outputs[0].Value as IEnumerable<IKnowledgePiece>;
            Assert.IsNotNull(value, "Output value should be a collection");
            Assert.IsEmpty(value, "Chunks should be empty for empty input");
        }

        /// <summary>
        /// GIVEN a very large input string,
        /// WHEN the Text input anchor is triggered,
        /// THEN Knowledge output should still return a non-empty collection of chunks and observers are triggered.
        /// </summary>
        [Test]
        public void OnTrigger_LargeInput_ReturnsKnowledgeChunks()
        {
            // GIVEN
            string text = new string('a', 1000) + "." + new string('b', 800) + ".";
            bool outputTriggered = false;
            this.convertTextToKnowledgeNode.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            this.convertTextToKnowledgeNode.Inputs[0].Trigger(text);

            // THEN
            Assert.IsTrue(outputTriggered, "Output should trigger observers");
            IEnumerable<IKnowledgePiece> value = this.convertTextToKnowledgeNode.Outputs[0].Value as IEnumerable<IKnowledgePiece>;
            Assert.IsNotNull(value);
            Assert.IsNotEmpty(value);
        }

        #endregion OnTrigger
    }
}