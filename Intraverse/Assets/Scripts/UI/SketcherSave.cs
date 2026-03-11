using DigitalTwinMaker.Assets;
using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
using inetum.unityUtils;
using Intraverse.GraphEditor.Implementation.View;

namespace Intraverse.UI
{
    /// <summary>
    /// A class to save and load current front end state.
    /// </summary>
    public class SketcherSave : Singleton<SketcherSave>
    {
        public SketcherSave() : base()
        {
            SketchAPI.OnUILoaded += Load;
        }

        /// <summary>
        /// Save current Sketcher Editor (front end) state.
        /// </summary>
        /// <returns></returns>
        public JsonEntity Save()
        {
            return new SketcherSaveData()
            {
                assetExplorerSave = AssetsPanel.instance.Save(),
                graphWindowSave = IntraverseGraphWindow.Instance.Save()
            };
        }

        /// <summary>
        /// Load a Sketcher Editor (front end) state.
        /// </summary>
        /// <param name="save"></param>
        public void Load(JsonEntity save)
        {
            object data = JsonUtility.Deserialize(JsonUtility.PreSerialize(save));

            switch (data)
            {
                case AssetsLibraryListSave assetSave:
                    // To open old saves
                    AssetsPanel.instance.Load(assetSave);
                    break;
                case SketcherSaveData sketcherSave:
                    AssetsPanel.instance.Load(sketcherSave.assetExplorerSave);
                    IntraverseGraphWindow.Instance.Load(sketcherSave.graphWindowSave);
                    break;
            }
        }
    }

    /// <summary>
    /// All data related to Sketcher front end that must be saved for a project.
    /// </summary>
    public class SketcherSaveData : JsonEntity
    {
        /// <summary>
        /// Data related to <see cref="AssetsPanel"/>
        /// </summary>
        public AssetsLibraryListSave assetExplorerSave;

        /// <summary>
        /// Data related to <see cref="IntraverseGraphWindow"/>
        /// </summary>
        public IntraverseGraphWindowSave graphWindowSave;
    }
}

