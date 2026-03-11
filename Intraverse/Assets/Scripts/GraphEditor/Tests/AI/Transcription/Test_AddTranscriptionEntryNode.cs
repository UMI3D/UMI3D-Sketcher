using Intraverse.GraphEditor.AI.Transcript;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace AI.Agent.Transcript
{
    [TestOf(typeof(AddTranscriptionEntryNode))]
    public class Test_AddTranscriptionEntryNode : AbstractAgentNodeTester
    {
        public void AddEntry_ValidTranscription()
        {
            // GIVEN
            AddTranscriptionEntryNode node = new(this.graphControllerMock.Object);
            Transcription transcription = new();
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[1].Trigger(transcription);
            node.Inputs[2].Trigger("Hello");

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("Hello\n", transcription.GenerateEntry());
        }

        public void AddEntry_NullTranscription()
        {
            // GIVEN
            AddTranscriptionEntryNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger("Hello");

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(trigger);
        }
    }
}