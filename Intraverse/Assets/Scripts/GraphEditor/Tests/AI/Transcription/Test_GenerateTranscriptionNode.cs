using Intraverse.GraphEditor.AI.Transcript;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace AI.Agent.Transcript
{
    [TestOf(typeof(GenerateTranscriptionNode))]
    public class Test_GenerateTranscriptionNode : AbstractAgentNodeTester
    {
        [Test]
        public void Generate_ValidTranscription()
        {
            // GIVEN
            GenerateTranscriptionNode node = new(this.graphControllerMock.Object);
            Transcription transcription = new();
            transcription.AddEntry("Hello");
            transcription.AddEntry("How are you?");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[1].Trigger(transcription);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("Hello\r\nHow are you?\r\n", node.Outputs[1].Value);
        }

        [Test]
        public void Generate_NullTranscription()
        {
            // GIVEN
            GenerateTranscriptionNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(trigger);
            Assert.AreEqual(string.Empty, node.Outputs[1].Value);
        }
    }
}