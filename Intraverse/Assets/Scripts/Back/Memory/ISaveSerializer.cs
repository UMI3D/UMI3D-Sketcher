using DigitalTwinMaker;

namespace Intraverse.Back.Memory
{
    public interface ISaveSerializer
    {
        /// <summary>
        /// Serialize current environment state.
        /// </summary>
        /// <param name="memory"></param>
        /// <returns></returns>
        TwinData WriteSaveAsString(TwinMemory memory);

        /// <summary>
        /// Serialize current environment diff.
        /// </summary>
        /// <param name="memory"></param>
        /// <returns></returns>
        TwinData WriteDiffSaveAsString(TwinMemoryDiff memoryDiff);
    }
}

