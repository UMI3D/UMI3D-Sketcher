using System;
using System.Collections;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public interface ITwinReader
    {
        bool IsSupportedExtension(string ext);
        IEnumerator ReadLocalFile(string pathFile, Action<TwinData> onSuccess, Action<string> onFailure);
        IEnumerator ReadFile(byte[] fileData, Action<TwinData> onSuccess, Action<string> onFailure);
        void ReadToTwinMemoryFirstPass(TwinData data, TwinMemory twinMemory);
        void ReadToTwinMemorySecondPass(TwinData data, TwinMemory twinMemory);
        void ReadToTwinMemoryDiffFirstPass(TwinData data, TwinMemoryDiff twinMemoryDiff);
        void ReadToTwinMemoryDiffSecondPass(TwinData data, TwinMemoryDiff twinMemoryDiff);
        List<string> SupportedExtension { get; }
    }

    public class TwinData
    {
        public string eventModuleData = null;
        public string twinData = null;
        public string localizedStringData = null;
        public string graphEditorData = null;
        public string gateData = null;
        public string parametersData = null;
        public string saveVersion = null;
        public string librariesData = null;
    }
}