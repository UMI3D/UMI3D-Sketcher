using System;
using System.Collections;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public interface ITwinWriter
    {
        List<string> GetSupportedExtension();
        void CloseAllStreams();
        IEnumerator WriteLocalFile(string path, TwinMemory twinMemory, string progressInfo, Action onSuccess, Action<string> onFailure);
        IEnumerator WriteLocalFile(string path, TwinMemoryDiff twinMemoryDiff, string progressInfo, Action onSuccess, Action<string> onFailure);
        IEnumerator WriteFileAsBytes(TwinMemory twinMemory, string progressInfo, Action<byte[]> onSuccess, Action<string> onFailure);
        IEnumerator WriteFileAsBytes(TwinData data, string progressInfo, Action<byte[]> onSuccess, Action<string> onFailure);
        IEnumerator WritePathsForFactory(TwinMemory twinMemory, string progressInfo, Action<FileListToUpload> onSuccess, Action<string> onFailure);
        IEnumerator WritePathsForFactoryNotLoaded(TwinData data, string progressInfo, string path, Action<FileListToUpload> onSuccess, Action<string> onFailure);
        IEnumerator WriteFileAsBytes(TwinMemoryDiff twinMemoryDiff, Action<byte[]> onSuccess, Action<string> onFailure);
        TwinData WriteFileAsString(TwinMemory twinMemory);
        TwinData WriteFileAsString(TwinMemoryDiff twinMemoryDiff);
    }
}
