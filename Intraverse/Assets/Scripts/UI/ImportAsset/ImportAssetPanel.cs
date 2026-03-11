using B83.Win32;
using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ImportAsset
{

    public class ImportAssetPanel : AbstractPopUp
    {
        #region Fields
        private static ImportAssetPanel Instance;

        private VisualElement assetsDroppedScrollView;
        private readonly List<ImporterItem> assetsDropped = new();
        private int nbModels = 0;

        public static Toggle importAllAssetsToggle;
        public static InspectorToggleRoundedField importAllAssetsAsProductToggle;

        #endregion

        #region Methods

        public ImportAssetPanel(VisualElement popUp) : base(popUp)
        {
            this.assetsDroppedScrollView = popUp.Q<VisualElement>("assetsDroppedScrollView");

            BindUI();

            UnityDragAndDropHook.OnDroppedFiles += (aFiles, aPos) =>
            {
                if (!PopUpManager.Instance.IsPopUpOpen && UIManager.Instance.IsEditorOpen)
                    CheckFiles(aFiles);
            };

            Instance = this;
        }

        /// <summary>
        /// Binds the general UI of the pop up
        /// </summary>
        public void BindUI()
        {
            Button closeButton = this.popUp.Q<Button>("closeLocalImportAssetsPopUp");
            closeButton.clickable.clicked += ClosePopUp;

            Button validateButton = this.popUp.Q<Button>("validateLocalImportAssetsPopUp");
            validateButton.clickable.clicked += ValidatePopUp;

            this.assetsDroppedScrollView = this.popUp.Q<ScrollView>("assetsDroppedScrollView");

            importAllAssetsToggle = this.popUp.Q<Toggle>("importAllAssetsToggle");
            importAllAssetsToggle.RegisterValueChangedCallback(e =>
            {
                foreach (ImporterItem asset in this.assetsDropped)
                    asset.SetWantToImport(e.newValue);

                if (e.newValue)
                    importAllAssetsToggle.AddToClassList("darkToggleActive");
                else
                    importAllAssetsToggle.RemoveFromClassList("darkToggleActive");
            });

            importAllAssetsAsProductToggle = this.popUp.Q<InspectorToggleRoundedField>("importAllAssetsAsProductToggle");

            importAllAssetsAsProductToggle.OnValueChanged += (newValue, addUndo) =>
            {
                foreach (ImporterItem asset in this.assetsDropped.Where(a => ((a.resourceType == Connector.ResourceInformation.RESOURCETYPE.Product)
                    || (a.resourceType == Connector.ResourceInformation.RESOURCETYPE.TwinAsset) || (a.resourceType == Connector.ResourceInformation.RESOURCETYPE.Material))))
                {
                    asset.SetImportAsProduct(newValue);
                }
            };
        }

        /// <summary>
        /// Used to import files from to a list of file path.
        /// </summary>
        /// <param name="aFiles"></param>
        public void ImportFiles(List<string> aFiles)
        {
            CheckFiles(aFiles);
        }

        /// <summary>
        /// Check if all files are importable.
        /// </summary>
        /// <param name="aFiles"></param>
        /// <param name="aPos"></param>
        private void CheckFiles(List<string> aFiles)
        {
            this.nbModels = 0;

            this.assetsDropped.Clear();
            this.assetsDroppedScrollView.Clear();

            foreach (string path in aFiles)
                CheckFile(path);

            if (this.assetsDropped.Count > 0)
            {
                if (this.nbModels > 0)
                    OpenPopUp();
                else
                    ValidatePopUp();
            }
        }

        /// <summary>
        /// Check one file. if some of them are directory, the methods searchs recursivly in the directory.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="parent"></param>
        private void CheckFile(string filePath, ImporterItem parent = null)
        {
            var fileInfo = new FileInfo(filePath);
            string extension = fileInfo.Extension.ToLower();

            ImporterItem item;

            if (fileInfo.Attributes.HasFlag(FileAttributes.Directory))
            {
                item = new ImporterItem(ImporterItem.AssetFileType.Directory, fileInfo)
                {
                    Foldout = UIManager.Instance.assetDroppedEntry.CloneTree().ElementAt(0)
                };

                if (this.assetsDropped.Count == 0)
                {
                    FolderItem folderSelected;
                    var selectedFolders = SketchAPI.AssetsExplorerItemsSelected.Where(a => a is FolderItem).ToList();

                    if (selectedFolders.Count > 0)
                        folderSelected = selectedFolders[^1] as FolderItem;
                    else
                        folderSelected = AssetsPanel.Instance.assetLibraryRoot;

                    string suffix = "";
                    int i = 0;

                    while (folderSelected.GetChildren().Find(c => c.AssetName == item.fileName + suffix) != null)
                    {
                        i++;
                        suffix = "(" + i.ToString() + ")";
                    }

                    item.fileName += suffix;
                }

                if (parent != null)
                    parent.AddChild(item);
                else
                    this.assetsDroppedScrollView.Add(item.Foldout);

                string[] files = Directory.GetFileSystemEntries(filePath, "*", SearchOption.TopDirectoryOnly);

                foreach (string f in files)
                    CheckFile(f, item);
            }
            else
            {
                item = new ImporterItem(ImporterItem.AssetFileType.Asset, fileInfo)
                {
                    Foldout = UIManager.Instance.assetDroppedEntry.CloneTree()
                };

                if (SketchAPI.IsExtensionLocallyLoadable(extension))
                {
                    this.nbModels++;

                    item.resourceType = Connector.ResourceInformation.RESOURCETYPE.TwinAsset;

                    if (parent != null)
                        parent.AddChild(item);
                    else
                        this.assetsDroppedScrollView.Add(item.Foldout);
                }
                else if (extension.Contains(LocalPoseLoader.POSE_EXTENSION))
                {
                    //Should not be done here
                    item.format = Connector.LocalLibrary.otherFormat;
                    LocalPoseLoader localPoseLoader = new();
                    if (!localPoseLoader.TryLoadPose(item.fileInfo.FullName, out _))
                    {
                        Debug.Log("Unable to import resource. UMI3DPose format is not respected.");
                        item.resourceType = Connector.ResourceInformation.RESOURCETYPE.Hidden;
                    }
                    else if (IntraversePoseRegister.Instance.PoseAnimationByAssetName.ContainsKey(localPoseLoader.GetPoseName(item.fileInfo.FullName)))
                    {
                        Debug.Log("Unable to import resource. A Pose with the same name is already imported. Please use unique names.");
                        item.resourceType = Connector.ResourceInformation.RESOURCETYPE.Hidden;
                    }
                    else
                        item.resourceType = Connector.ResourceInformation.RESOURCETYPE.Pose;
                }
                else if (SketchAPI.IsExtensionALocalResource(extension))
                {
                    item.SetImportAsProduct(false);
                    item.resourceType = Connector.ResourceInformation.RESOURCETYPE.Resource;
                    item.Foldout.Q<VisualElement>("importAsProductToggle").style.display = DisplayStyle.None;

                    parent?.AddChild(item);
                }
                else
                {
                    item.resourceType = Connector.ResourceInformation.RESOURCETYPE.Hidden;

                    parent?.AddChild(item);
                }
            }

            this.assetsDropped.Add(item);
        }

        public override void ValidatePopUp()
        {
            var filesToImport = new List<ImportFileInfo>();
            var graphsToImport = new List<string>();
            string graphExtension = "." + GraphSaveData.EXTENSION;

            foreach (ImporterItem asset in this.assetsDropped)
            {
                if (asset.type == ImporterItem.AssetFileType.Asset && asset.wantToImport == true)
                {
                    string folderPath = ""; //To import resources in a folder if one is selected

                    var selectedFolders = SketchAPI.AssetsExplorerItemsSelected.Where(a => a is FolderItem && a.canModify).ToList();

                    if (selectedFolders.Count > 0)
                        folderPath = selectedFolders[^1].GetPath();
                    else if (AssetsPanel.Instance.AssetWhoseContentDisplayedInExplorer is FolderItem folder && AssetsPanel.Instance.AssetWhoseContentDisplayedInExplorer.canModify)
                        folderPath = folder.GetPath();

                    if (string.IsNullOrEmpty(folderPath) || !folderPath.StartsWith("Imported Asset/"))
                        folderPath = "Imported Asset/";

                    string directory = "";
                    ImporterItem currentParent = asset.parent;

                    while (currentParent != null)
                    {
                        if (!(ImporterItem.formats.Contains(currentParent.fileName) && currentParent.fileName.CompareTo(asset.format) == 0))
                            directory = currentParent.fileName + "/" + directory;

                        currentParent = currentParent.parent;
                    }

                    directory = folderPath + directory;

                    if (Path.GetExtension(asset.fileInfo.FullName) == graphExtension)
                        graphsToImport.Add(asset.fileInfo.FullName);
                    else
                        filesToImport.Add(new ImportFileInfo(asset.fileInfo.FullName, asset.resourceType, IsAVideoFile(asset.fileInfo.FullName.Split('.').Last()), asset.format, directory));
                }
            }

            UIManager.Instance.SetLoadingScreen("ImportAssets", true);

            async void OnFileImported()
            {
                UIManager.Instance.SetLoadingScreen("ImportAssets", false);

                await (Intraverse.GraphEditor.Common.GraphEditor.controller as IIntraverseGraphEditorController)
                    .ImportGraphAsync(graphsToImport);
            }

            ;

            SketchAPI.ImportFiles(filesToImport, OnFileImported, OnFileImported);

            ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();

            this.assetsDropped.Clear();

            importAllAssetsAsProductToggle.SetValueWithoutNotify(false);
            importAllAssetsToggle.value = true;
        }

        /// <summary>
        /// If all files are imported (or not imported if value is False), change the status of the importAllAssetsToggle
        /// </summary>
        /// <param name="value"></param>
        public static void CheckIfAllFilesAreImported(bool value)
        {
            bool haveTheSameStatus = true;

            foreach (ImporterItem asset in Instance.assetsDropped)
            {
                if (asset.wantToImport != value)
                {
                    haveTheSameStatus = false;
                    break;
                }
            }

            if (haveTheSameStatus)
                importAllAssetsToggle.value = value;
        }

        /// <summary>
        /// If all files are imported as product (or not imported as product if value is False), change the status of the importAllAssetsAsProductToggle
        /// </summary>
        /// <param name="value"></param>
        public static void CheckIfAllFilesAreImportedAsProduct(bool value)
        {
            List<bool> importAsProductValues = new();

            foreach (ImporterItem asset in Instance.assetsDropped.Where(a => ((a.resourceType == Connector.ResourceInformation.RESOURCETYPE.Product) || (a.resourceType == Connector.ResourceInformation.RESOURCETYPE.TwinAsset))))
            {
                importAsProductValues.Add(asset.importAsProduct);
            }

            importAllAssetsAsProductToggle.SetValue(importAsProductValues);
        }

        /// <summary>
        /// Check if the <paramref name="extension"/> is a supported video format.
        /// </summary>
        /// <param name="extension">Format : without the dot. Ex : mp4 is correct wheras .mp4 is not.</param>
        private bool IsAVideoFile(string extension)
        {
            extension = extension.Trim().ToLower();

            var supportedVideoFormat = new List<string> { "mov", "mp4", "mpg", "mpeg", "asf", "avi", "dv", "m4v", "ogv", "vp8", "webm", "wmv" };

            return supportedVideoFormat.Contains(extension);
        }

        #endregion
    }
}