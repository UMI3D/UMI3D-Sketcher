using DigitalTwinMaker;

namespace Intraverse.Back.Memory
{
    public interface ISaveDeserializer
    {
        SerializerType SerializerType { get; }

        void DeserializeSaveFirstPass(TwinData data, TwinMemory twinMemory);

        void DeserializeSaveSecondPass(TwinData data, TwinMemory twinMemory);

        void DeserializeSaveDiffFirstPass(TwinData data, TwinMemoryDiff twinMemoryDiff);

        void DeserializeSaveDiffSecondPass(TwinData data, TwinMemoryDiff twinMemoryDiff);
    }
}