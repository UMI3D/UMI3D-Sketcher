using Intraverse.GraphEditor.AI.Transcript;
using NUnit.Framework;

namespace AI.Agent.Transcript
{
    [TestOf(typeof(CreateTranscriptionNode))]
    public class Test_CreateTranscriptionNode : AbstractAgentNodeTester
    {
        [Test]
        public void CreateTranscription_ValidInputs()
        {
            // GIVEN & WHEN
            CreateTranscriptionNode node = new(this.graphControllerMock.Object);

            // THEN
            Transcription transcription = node.Outputs[0].Value as Transcription;
            Assert.IsNotNull(transcription);
        }
    }
}
