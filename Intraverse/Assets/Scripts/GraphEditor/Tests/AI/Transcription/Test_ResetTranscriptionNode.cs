using Intraverse.GraphEditor.AI.Transcript;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace AI.Agent.Transcript
{
    [TestOf(typeof(ResetTranscriptionNode))]
    public class Test_ResetTranscriptionNode : AbstractAgentNodeTester
    {
        [Test]
        public void Reset_ValidTranscription()
        {
            // GIVEN
            ResetTranscriptionNode node = new(this.graphControllerMock.Object);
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
            Assert.AreEqual(string.Empty, transcription.GenerateEntry());
        }

        [Test]
        public void Reset_NullTranscription()
        {
            // GIVEN
            ResetTranscriptionNode node = new(this.graphControllerMock.Object);
            Transcription transcription = new();
            transcription.AddEntry("Hello");
            transcription.AddEntry("How are you?");
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[1].Trigger(transcription);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(trigger);
            Assert.AreEqual(string.Empty, transcription.GenerateEntry());
        }
    }
}