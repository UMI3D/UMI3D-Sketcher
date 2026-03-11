using DigitalTwinMaker.Assets;
using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
using inetum.unityUtils;
using Intraverse.Front.Sketcher.Windows;
using System.Collections.Generic;

namespace Intraverse.UI
{
    /// <summary>
    /// A class to save and load current front end state.
    /// </summary>
    public class SketcherSave : Singleton<SketcherSave>
    {
        private readonly IWindowManager windowManager;

        public SketcherSave() : base() { }

        public SketcherSave(IWindowManager windowManager) : this()
        {
            this.windowManager = windowManager;
            SketchAPI.OnUILoaded += Load;
        }

        /// <summary>
        /// Save current Sketcher Editor (front end) state.
        /// </summary>
        /// <returns></returns>
        public JsonEntity Save()
        {
            List<AbstractWindowSave> windowSaves = new(this.windowManager.SaveWindows());

            return new SketcherSaveData()
            {
                assetExplorerSave = AssetsPanel.instance.Save(),
                windowSaves = windowSaves
            };
        }

        /// <summary>
        /// Load a Sketcher Editor (front end) state.
        /// </summary>
        /// <param name="save"></param>
        public void Load(JsonEntity save)
        {
            JsonEntity data = save;

            if (save is not SketcherSaveData)
                data = JsonUtility.Deserialize(JsonUtility.PreSerialize(save)) as JsonEntity;

            switch (data)
            {
                case AssetsLibraryListSave assetSave:
                    // To open old saves
                    AssetsPanel.instance.Load(assetSave);
                    break;
                case SketcherSaveData sketcherSave:
                    AssetsPanel.instance.Load(sketcherSave.assetExplorerSave);
                    this.windowManager.LoadWindowSaves(sketcherSave.windowSaves);
                    break;
            }
        }
    }

    /// <summary>
    /// All data related to Sketcher front end that must be saved for a project.
    /// </summary>
    [System.Serializable]
    public class SketcherSaveData : JsonEntity
    {
        /// <summary>
        /// Data related to <see cref="AssetsPanel"/>
        /// </summary>
        public AssetsLibraryListSave assetExplorerSave;

        /// <summary>
        /// Data related to all window.
        /// </summary>
        public List<AbstractWindowSave> windowSaves = new();
    }
}

