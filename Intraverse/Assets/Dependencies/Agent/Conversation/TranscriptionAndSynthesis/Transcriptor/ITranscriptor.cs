namespace com.inetum.agent.conversation
{
    public interface ITranscriptor
    {
        bool IsTranscripting { get; }
        string Transcription { get; }

        void StartTranscription();

        void StopTranscription();
    }
}