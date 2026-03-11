using DigitalTwinMaker.Connector;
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
        #region Old save (2.9.x and previous)

        [System.Obsolete("For old save")]
        public string twinData = null;

        #endregion

        #region New save (2.10.x+)

        /// <summary>
        /// A <see cref="SceneData"/> serialized.
        /// </summary>
        public string sceneData;

        /// <summary>
        /// A <see cref="ResourcesData"/> serialized.
        /// </summary>
        public string resourcesData;

        /// <summary>
        /// A <see cref="IUMI3DManagementService.UMI3DServerSettings"/> serialized.
        /// </summary>
        public string serverSettings;

        public string frontendData;

        public string processEditorData;

        public string diffData;

        #endregion

        public string eventModuleData = null;

        public string graphEditorData = null;

        public string gateData = null;

        public string parametersData = null;

        public string saveVersion = null;

        public string librariesData = null;

        public SerializerType serializerType = SerializerType.OldCustomSerializer;

        [System.Serializable]
        public class SceneData
        {
            public string SketcherVersion { get; set; } = string.Empty;

            public string Version { get; set; }

            public ProjectType ProjectType { get; set; }

            public AssetInstance SceneRoot { get; set; }

            public List<AssetInstance> SceneObjects { get; set; }

            public List<LayerDescription> Layers { get; set; }
        }

        [System.Serializable]
        public class ResourcesData
        {
            public List<RequiredConnector> Connectors { get; set; }

            public List<ResourceInformation> Resources { get; set; }

            public List<AssetMaterialAssetInformation> Materials { get; set; }

            public List<AssetScriptableObjectAssetInformation> ScriptableObjects { get; set; }
        }
    }

    public enum SerializerType { OldCustomSerializer, Newtonsoft }
}