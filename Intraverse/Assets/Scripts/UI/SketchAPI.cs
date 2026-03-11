using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Factory;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.Viewport;
using Gfi.Utils.Json;
using inetum.unityUtils.systemIO;
using Intraverse.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.cdk;
using umi3d.common;
using umi3d.edk;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace DigitalTwinMaker.UI
{
    public class SketchAPI
    {
        #region Fields

        public static ProjectType currentProjectType;

        private static readonly Dictionary<ulong, bool> needPreview = new();

        //Object Selection
        private static List<AssetGraphPanel> currentItemsSelected = new();
        public static List<AssetGraphPanel> CurrentItemsSelected
        {
            get => currentItemsSelected;
            private set => currentItemsSelected = value;
        }

        private static readonly List<AbstractAsset> currentAssetSelected = new();

        //AssetsLibrary Selection
        private static readonly List<AbstractAssetItem> assetsExplorerItemsSelected = new();
        public static List<AssetsLibraryItem> AssetsLibraryItemsSelected
        {
            get
            {
                var res = new List<AssetsLibraryItem>();
                foreach (AbstractAssetItem asset in assetsExplorerItemsSelected)
                    if (asset is AssetsLibraryItem libraryItem)
                        res.Add(libraryItem);

                return res;
            }
        }
        public static List<AbstractAssetItem> AssetsExplorerItemsSelected => assetsExplorerItemsSelected;

        // Status
        public static bool areServerSettingsSaved = false;
        public static bool isUMI3DServerLaunched = false;

        #endregion

        #region Events
        public delegate void SketchAPIBasicEvent();
        public delegate void LoadFinishEvent(ProjectType type);

        //Selection
        public static event SketchAPIBasicEvent OnItemAddedToSelection;
        public static event SketchAPIBasicEvent OnItemRemovedFromSelection;
        public static event SketchAPIBasicEvent NothingIsSelected;

        //Loading
        public static event SketchAPIBasicEvent OnLoadStarted;
        public static event LoadFinishEvent OnLoadFinished;

        //Server
        public static UnityEvent<IUMI3DManagementService.UMI3DServerSettings> onIUMI3DSettingsEventChanged = new();
        public static UnityEvent onUMI3DLaunched = new();
        public static UnityEvent onUMI3DStopped = new();

        //Factory
        public static UMI3DAuthenticationRequiredEvent onFactoryAuthenticationRequired = new();
        public static UnityEvent onFactoryAuthenticationSuccess = new();
        public static UnityEvent onFactoryAuthenticationFailure = new();
        public static LockViewRequired onLockViewRequired = new();

        //License
        public static UnityEvent<Dreamtime.Security.LicenseReason> onLicenseRequired = new();
        public static UnityEvent<Dreamtime.Security.LicenseReason> onLicenseUpdated = new();

        //Connector 
        public static UnityEvent onConnectorTypeModified = new();
        public static ConnectorEvent onConnectorAdded = new();
        public static ConnectorEvent onConnectorUpdated = new();
        public delegate void OnConnectorDeletedDelegate(IConnector connector);
        public static event OnConnectorDeletedDelegate OnConnectorDeleted;

        //Get Information

        public delegate void OnDataSourceLoadedDelegate(IDataSourceConnector connector, List<DataSource> sources);
        public static event OnDataSourceLoadedDelegate OnDataSourceLoaded;

        public delegate void OnErrorMessageDelegate(string errorMessageLabel, string errorMessage);
        public static event OnErrorMessageDelegate OnInformationLoadingFailed;

        //MultiEditon
        public static event SketchAPIBasicEvent OnMultiEditionStart;
        public static event SketchAPIBasicEvent OnMultiEditionEnd;

        //TwinAsset.Product.Part modifications
        public delegate void OnAssetAddedDelegate(AbstractAsset asset);
        public delegate void OnAssetDelegate(int assetId);
        public delegate void OnAssetComponentDelegate(int assetId, AbstractComponent component);
        public delegate void OnAssetMaterialLifeDelegate(PlayAPI.MaterialAssetInformation materialInformation);
        public delegate void OnAssetScriptableObjectLifeDelegate(PlayAPI.ScriptableObjectAssetInformation scriptableObjectInformation);
        public delegate void OnAssetIntDelegate(int assetId, int value);
        public delegate void OnAssetBoolDelegate(int assetId, bool value);
        public delegate void OnAssetStringDelegate(int assetId, string value);
        public delegate void OnAssetUMI3DVector3Delegate(int assetId, umi3d.common.Vector3Dto value);
        public delegate void OnAssetMaterialDelegate(int assetId, MaterialOverrider material);
        public delegate void OnAssetVector3Delegate(int assetId, Vector3 value);
        public delegate void OnAssetIntIntDelegate(int assetId, int value, int value2);
        public delegate void OnAssetDataSourceDelegate(int assetId, DataSource dataSource);
        public delegate void OnAssetConnectorDelegate(int assetId, IConnector connector);
        public static event OnAssetAddedDelegate OnAssetAdded;
        public static event OnAssetComponentDelegate OnAssetComponentAdded;
        public static event OnAssetComponentDelegate OnAssetComponentRemoved;
        public static event OnAssetMaterialLifeDelegate OnAssetMaterialCreated;
        public static event OnAssetMaterialLifeDelegate OnAssetMaterialDestroyed;
        public static event OnAssetScriptableObjectLifeDelegate OnAssetScriptableObjectCreated;
        public static event OnAssetScriptableObjectLifeDelegate OnAssetScriptableObjectDestroyed;
        public static event OnAssetIntDelegate OnAssetPositionAsChildModified;
        public static event OnAssetStringDelegate OnAssetLabelModified;
        public static event OnAssetBoolDelegate OnAssetAlwaysVisibleModified;
        public static event OnAssetBoolDelegate OnAssetFailedToLoadModified;
        public static event OnAssetUMI3DVector3Delegate OnAssetPositionModified;
        public static event OnAssetUMI3DVector3Delegate OnAssetRotationModified;
        public static event OnAssetUMI3DVector3Delegate OnAssetScaleModified;
        public static event OnAssetBoolDelegate OnAssetImmersiveOnlyModified;
        public static event OnAssetBoolDelegate OnAssetTraversableModified;
        public static event OnAssetBoolDelegate OnAssetBlockingInteractionModified;
        public static event OnAssetBoolDelegate OnAssetPartOfNavMeshModified;
        public static event OnAssetBoolDelegate OnAssetIndicatorDisplayModified;
        public static event OnAssetVector3Delegate OnAssetIndicatorDeltaModified;
        public static event OnAssetBoolDelegate OnAssetVisibleModified;
        public static event OnAssetBoolDelegate OnAssetMaterialOverrideStateModified;
        public static event OnAssetMaterialDelegate OnAssetMaterialAdded;
        public static event OnAssetMaterialDelegate OnAssetMaterialRemoved;
        public static event OnAssetVector3Delegate OnAssetPositionTransformModifiableModified;
        public static event OnAssetVector3Delegate OnAssetRotationTransformModifiableModified;
        public static event OnAssetBoolDelegate OnAssetScaleTransformModifiableModified;
        public static event OnAssetIntIntDelegate OnAssetAddChild;
        public static event OnAssetIntDelegate OnAssetRemoveChild;
        public static event OnAssetIntIntDelegate OnAssetParentChanged;
        public static event OnAssetDataSourceDelegate OnAssetDataSourceAdded;
        public static event OnAssetDataSourceDelegate OnAssetDataSourceRemoved;
        public static event OnAssetConnectorDelegate OnAssetConnectorModified;
        public static event OnAssetDelegate OnProductFullyLoaded;
        public static event OnAssetDelegate OnAssetRemoved;

        //Resource
        public delegate void ResourceDelegate(ResourceInformation ressource);
        public static event ResourceDelegate OnResourceAdded;
        public static event ResourceDelegate OnResourceDeleted;
        public static event ResourceDelegate OnResourceModified;

        public delegate void MaterialDelegate(MaterialAsset.MaterialAsset asset);
        public static event MaterialDelegate OnMaterialUpdated;

        //Components
        public delegate void OnComponentModifiedDelegate(AbstractComponent component);
        public static event OnComponentModifiedDelegate OnComponentModified;

        //Reset 
        public delegate void OnResetDelegate();
        public static event OnResetDelegate OnReset;

        //UI
        public delegate void OnUILoadedDelegate(JsonEntity json);
        public static event OnUILoadedDelegate OnUILoaded;

        //Layer
        public delegate void LayerEventDelegate(Layer layer);
        public static event LayerEventDelegate OnLayerAdded;
        public static event LayerEventDelegate OnLayerModified;
        public static event LayerEventDelegate OnLayerRemoved;

        //Console
        public delegate void ConsoleLogDelegate(DTMLog log, bool displayUI);
        public static event ConsoleLogDelegate OnConsoleLog;

        /// -----------------------------------------------------

        //Undo/Redo
        public delegate void OnUndoRedoChangedDelegate(bool canUndoRedo, int undoCount, int redoCount);
        public static event OnUndoRedoChangedDelegate OnUndoRedoChanged;

        //LoadingProgress
        public delegate void OnLoadingProgressDelegate(string info, float percentage);
        public static event OnLoadingProgressDelegate OnLoadingProgress;

        //Save loading

        public static bool IsSaveLoading { get; private set; }
        public static bool IsSaveDiffLoading { get; private set; }

        #endregion

        #region Methods

        public static void Init()
        {
            PullComponentsInformation();
            PullMaterialAssetInformation();
            PullScriptableObjectAssetInformation();

            //Connector
            PlayAPI.onConnectorTypeModified.AddListener(() => onConnectorTypeModified?.Invoke());
            PlayAPI.onConnectorAdded.AddListener(OnConnectorAdded);
            PlayAPI.onConnectorDeleted.AddListener(connector => { OnConnectorDeleted(connector); UIManager.Instance.DisplaySceneEditor(); });

            //Server
            PlayAPI.onUMI3DServerSettingsChanged.AddListener((content) => { onIUMI3DSettingsEventChanged?.Invoke(content); });
            PlayAPI.onUMI3DLaunched.AddListener(() => { isUMI3DServerLaunched = true; onUMI3DLaunched?.Invoke(); });
            PlayAPI.onUMI3DStopped.AddListener(() => { isUMI3DServerLaunched = false; onUMI3DStopped?.Invoke(); });

            //Factory
            PlayAPI.onFactoryAuthenticationRequired.AddListener((m, s, c, msg) => onFactoryAuthenticationRequired?.Invoke(m, s, c, msg));
            PlayAPI.onFactoryAuthenticationSuccess.AddListener(() => onFactoryAuthenticationSuccess?.Invoke());
            PlayAPI.onFactoryAuthenticationFailure.AddListener(() => onFactoryAuthenticationFailure?.Invoke());

            PlayAPI.onlockViewRequired.AddListener((b, a) => onLockViewRequired?.Invoke(b, a));

            //License
            PlayAPI.onLicenseRequired.AddListener(reason => onLicenseRequired?.Invoke(reason));
            PlayAPI.onLicenseUpdated.AddListener(reason => onLicenseUpdated?.Invoke(reason));

            //AsbtractAssetModification modifications
            PlayAPI.onAssetAdded.AddListener(asset => { OnAssetAdded?.Invoke(asset); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetRemoved.AddListener(assetId => { OnAssetRemoved?.Invoke(assetId); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onProductFullyLoaded.AddListener(productId => { OnProductFullyLoaded?.Invoke(productId); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetComponentAdded.AddListener((assetId, component) => { OnAssetComponentAdded?.Invoke(assetId, component); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetComponentRemoved.AddListener((assetId, component) => { OnAssetComponentRemoved?.Invoke(assetId, component); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetMaterialCreated.AddListener((material) =>
            {
                PlayAPI.MaterialAssetInformation info = PlayAPI.GetMaterialAsset(material);
                OnAssetMaterialCreated?.Invoke(info); UIManager.Instance.DisplaySceneEditor();
            });
            PlayAPI.onAssetMaterialDestroyed.AddListener((material) =>
            {
                PlayAPI.MaterialAssetInformation info = PlayAPI.GetMaterialAsset(material);
                OnAssetMaterialDestroyed?.Invoke(info); UIManager.Instance.DisplaySceneEditor();
            });

            PlayAPI.onAssetScriptableObjectCreated.AddListener((scriptableObject) =>
            {
                PlayAPI.ScriptableObjectAssetInformation info = PlayAPI.GetScriptableObjectAsset(scriptableObject);
                OnAssetScriptableObjectCreated?.Invoke(info); UIManager.Instance.DisplaySceneEditor();
            });
            PlayAPI.onAssetScriptableObjectDestroyed.AddListener((scriptableObject) =>
            {
                PlayAPI.ScriptableObjectAssetInformation info = PlayAPI.GetScriptableObjectAsset(scriptableObject);
                OnAssetScriptableObjectDestroyed?.Invoke(info); UIManager.Instance.DisplaySceneEditor();
            });

            PlayAPI.onAssetLabelModified.AddListener((assetId, label) => { OnAssetLabelModified?.Invoke(assetId, label); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetAlwaysVisibleModified.AddListener((assetId, alwaysVisible) => { OnAssetAlwaysVisibleModified?.Invoke(assetId, alwaysVisible); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetFailedToLoadModified.AddListener((assetId, failedToLoad) => { OnAssetFailedToLoadModified?.Invoke(assetId, failedToLoad); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetImmersiveOnlyModified.AddListener((assetId, immersiveOnly) => { OnAssetImmersiveOnlyModified?.Invoke(assetId, immersiveOnly); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetTraversableModified.AddListener((assetId, traversable) => { OnAssetTraversableModified?.Invoke(assetId, traversable); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetBlockingInteractionModified.AddListener((assetId, blocking) => { OnAssetBlockingInteractionModified?.Invoke(assetId, blocking); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetPartOfNavMeshModified.AddListener((assetId, partOfNavMesh) => { OnAssetPartOfNavMeshModified?.Invoke(assetId, partOfNavMesh); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetIndicatorDisplayModified.AddListener((assetId, display) => { OnAssetIndicatorDisplayModified?.Invoke(assetId, display); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetIndicatorDeltaModified.AddListener((assetId, delta) => { OnAssetIndicatorDeltaModified?.Invoke(assetId, delta); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetPositionModified.AddListener((assetId, position) => { OnAssetPositionModified?.Invoke(assetId, position); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetRotationModified.AddListener((assetId, rotation) => { OnAssetRotationModified?.Invoke(assetId, rotation); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetScaleModified.AddListener((assetId, scale) => { OnAssetScaleModified?.Invoke(assetId, scale); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetVisibleModified.AddListener((assetId, visible) => { OnAssetVisibleModified?.Invoke(assetId, visible); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetMaterialOverrideStateModified.AddListener((assetId, materialOverrideState) => { OnAssetMaterialOverrideStateModified?.Invoke(assetId, materialOverrideState); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetMaterialAdded.AddListener((assetId, material) => { OnAssetMaterialAdded?.Invoke(assetId, material); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetMaterialRemoved.AddListener((assetId, material) => { OnAssetMaterialRemoved?.Invoke(assetId, material); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetPositionTransformModifiableModified.AddListener((assetId, positionTransformModifiable) => { OnAssetPositionTransformModifiableModified?.Invoke(assetId, positionTransformModifiable); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetRotationTransformModifiableModified.AddListener((assetId, rotationTransformModifiable) => { OnAssetRotationTransformModifiableModified?.Invoke(assetId, rotationTransformModifiable); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetScaleTransformModifiableModified.AddListener((assetId, scaleTransformModifiable) => { OnAssetScaleTransformModifiableModified?.Invoke(assetId, scaleTransformModifiable); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetPositionAsChildModified.AddListener((assetId, positionAsChild) => { OnAssetPositionAsChildModified?.Invoke(assetId, positionAsChild); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetAddChild.AddListener((assetId, childId, childPosition) => { OnAssetAddChild?.Invoke(assetId, childId, childPosition); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetRemoveChild.AddListener((assetId, childId) => { OnAssetRemoveChild?.Invoke(assetId, childId); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetParentChanged.AddListener((assetId, parentId, positionAsChild) => { OnAssetParentChanged?.Invoke(assetId, parentId, positionAsChild); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetDataSourceAdded.AddListener((assetId, dataSource) => { OnAssetDataSourceAdded?.Invoke(assetId, dataSource); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetDataSourceRemoved.AddListener((assetId, dataSource) => { OnAssetDataSourceRemoved?.Invoke(assetId, dataSource); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onAssetConnectorModified.AddListener((assetId, connector) => { OnAssetConnectorModified?.Invoke(assetId, connector); UIManager.Instance.DisplaySceneEditor(); });

            // Resource modifications
            PlayAPI.onResourceAdded.AddListener(resource => { OnResourceAdded?.Invoke(resource); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onResourceDeleted.AddListener(resource => { OnResourceDeleted?.Invoke(resource); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onResourceModified.AddListener(resource => { OnResourceModified?.Invoke(resource); UIManager.Instance.DisplaySceneEditor(); });
            PlayAPI.onAssetUpdated.AddListener(OnAssetUpdated);

            //Component modification
            PlayAPI.onComponentModified.AddListener(component => { OnComponentModified?.Invoke(component); UIManager.Instance.DisplaySceneEditor(); });

            PlayAPI.onMaterialModified.AddListener(material => { OnMaterialUpdated?.Invoke(material); });

            PlayAPI.onAddonUpdated.AddListener(connector =>
            {
                onConnectorUpdated.Invoke(connector);
                PullComponentsInformation();
                PullMaterialAssetInformation();
                PullScriptableObjectAssetInformation();
            });

            //New
            PlayAPI.onReset.AddListener(() =>
            {
                NothingIsSelected?.Invoke();
                currentItemsSelected.Clear();
                isIsolateModeOn = false;
                PullComponentsInformation();
                PullMaterialAssetInformation();
                PullScriptableObjectAssetInformation();
                OnReset?.Invoke();
                UIManager.Instance.DisplaySceneEditor();
            });

            //UI
            PlayAPI.onUILoaded.AddListener(json => OnUILoaded?.Invoke(json));

            //Loading
            PlayAPI.onProjectLoadStarted.AddListener(() =>
            {
                IsSaveLoading = true;
                IsSaveDiffLoading = true;
                OnLoadStarted?.Invoke();
            });

            PlayAPI.onProjectLoadFinished.AddListener(async (ProjectType type) =>
            {
                // After a save loading, components can start their initialization so wait a bit for it to consider the project as loaded.
                for (int i = 0; i < 3; i++)
                {
                    await UMI3DAsyncManager.Yield();
                }

                currentProjectType = type;
                IsSaveLoading = false;

                UIManager.Instance.DisplaySceneEditor();

                OnLoadFinished?.Invoke(type);

                UnSelectAll();
            });

            PlayAPI.onProjectLoadDiffStarted.AddListener(() =>
            {
                UIManager.Instance.SetLoadingScreen("LoadingSaveDiff", true);
            });

            PlayAPI.onProjectLoadDiffFinished.AddListener(() =>
            {
                IsSaveDiffLoading = false;
                UIManager.Instance.SetLoadingScreen("LoadingSaveDiff", false);
            });

            PlayAPI.onLoadStarted.AddListener(reason => UIManager.Instance.SetLoadingScreen(reason, true));
            PlayAPI.onLoadFinished.AddListener(reason => UIManager.Instance.SetLoadingScreen(reason, false));

            //Start of Dreamtime, if not saved diffs
            PlayAPI.onStartUnsavedLocalDiffs.AddListener(() =>
            {
                UIManager.Instance.recuperateUnsavedLocalFilePopUp.OpenPopUp();
            });

            //Layer
            PlayAPI.onLayerAdded.AddListener(layer => { UIManager.Instance.DisplaySceneEditor(); OnLayerAdded?.Invoke(layer); });
            PlayAPI.onLayerModified.AddListener(layer => { UIManager.Instance.DisplaySceneEditor(); OnLayerModified?.Invoke(layer); });
            PlayAPI.onLayerRemoved.AddListener(layer => { UIManager.Instance.DisplaySceneEditor(); OnLayerRemoved?.Invoke(layer); });

            //MutliEdition
            PlayAPI.onMultiEditionStart.AddListener(() => OnMultiEditionStart?.Invoke());
            PlayAPI.onMultiEditionEnd.AddListener(() => OnMultiEditionEnd?.Invoke());

            //Console
            PlayAPI.onConsoleLog.AddListener((log, display) => OnConsoleLog?.Invoke(log, display));

            //Undo/Redo
            PlayAPI.onUndoRedoChanged.AddListener((canUndoRedo, undoCount, redoCount) => OnUndoRedoChanged?.Invoke(canUndoRedo, undoCount, redoCount));

            //LoadingProgress
            PlayAPI.onLoadingProgress.AddListener((info, percentage) => OnLoadingProgress?.Invoke(info, percentage));
        }

        #region Log

        public static void Log(string message, LOG_SEVERITY severity, bool openPopUp = false)
        {
            PlayAPI.Log(message, severity, openPopUp);
        }

        #endregion

        #region Misc

        public static void CancelLoading()
        {
            PlayAPI.CancelLoading();
        }

        #endregion

        #region Object Selection

        private static bool multiSelectionPerformed = false;

        public static void StartMultiSelection()
        {
            multiSelectionPerformed = true;
        }

        public static void StopMultiSelection()
        {
            multiSelectionPerformed = false;
            OnItemAddedToSelection?.Invoke();
        }

        public static void AddObjectToSelection(AssetGraphPanel panel)
        {
            if (currentItemsSelected.Contains(panel))
                return;

            currentItemsSelected.Add(panel);

            if (currentItemsSelected.Count > 1 && multiSelectionPerformed)
            {
                //Optimization because each time OnItemAddedToSelection is invokedn the inspector is refreshed.
            }
            else
            {
                OnItemAddedToSelection?.Invoke();
            }
        }

        public static void RemoveObjectFromSelection(AssetGraphPanel panel)
        {
            if (!currentItemsSelected.Contains(panel))
            {
                Debug.LogError("You try to remove from selection an object which is not selected");
                return;
            }

            currentItemsSelected.Remove(panel);
            OnItemRemovedFromSelection?.Invoke();

            if (currentItemsSelected.Count == 0)
                NothingIsSelected?.Invoke();
        }

        public static void UnSelectAll()
        {
            foreach (AssetGraphPanel panel in CurrentItemsSelected.ToList())
            {
                panel.UnSelect(false);

                if (!currentItemsSelected.Contains(panel))
                {
                    Debug.LogError("You try to remove from selection an object which is not selected");
                    continue;
                }

                currentItemsSelected.Remove(panel);
            }

            NothingIsSelected?.Invoke();
        }

        /// <summary>
        /// Retrieves the AsbtractAsset owned but the current objects selected.
        /// </summary>
        public static void RetrievesAssets()
        {
            currentAssetSelected.Clear();

            foreach (AssetGraphPanel panel in currentItemsSelected)
            {
                currentAssetSelected.Add(panel.GetData());
            }
        }

        /// <summary>
        /// Returns the degrees of freedom for the transform of the current selection.
        /// </summary>
        /// <returns>(DofTransaltion, DofRotation, DofScale)</returns>
        public static (Vector3, Vector3, bool) GetDofOfSelection()
        {
            Vector3 DOFTransalation = Vector3.one;
            Vector3 DOFRotation = Vector3.one;
            bool isScaleAvailable = true;

            foreach (AssetGraphPanel obj in CurrentItemsSelected)
            {

                Vector3 currentDOFTranslation = obj.GetDOFTranslation();
                if (currentDOFTranslation.x == 0) DOFTransalation.x = 0;
                if (currentDOFTranslation.y == 0) DOFTransalation.y = 0;
                if (currentDOFTranslation.z == 0) DOFTransalation.z = 0;

                Vector3 currentDOFRotation = obj.GetDOFRotation();
                if (currentDOFRotation.x == 0) DOFRotation.x = 0;
                if (currentDOFRotation.y == 0) DOFRotation.y = 0;
                if (currentDOFRotation.z == 0) DOFRotation.z = 0;

                if (!obj.GetDOFScale()) isScaleAvailable = false;
            }

            return (DOFTransalation, DOFRotation, isScaleAvailable);
        }

        #endregion

        #region AssetLibrary/Explorer Selection

        public static void AddItemToAssetExplorerSelection(AbstractAssetItem item)
        {
            if (!assetsExplorerItemsSelected.Contains(item))
            {
                assetsExplorerItemsSelected.Add(item);
            }
        }

        public static void RemoveItemToAssetExplorerSelection(AbstractAssetItem item)
        {
            if (assetsExplorerItemsSelected.Contains(item))
            {
                assetsExplorerItemsSelected.Remove(item);
            }
        }

        public static void UnSelectAllAssetsExplorerItems()
        {
            foreach (AbstractAssetItem item in assetsExplorerItemsSelected.ToList())
            {
                item.UnSelect();
            }
        }

        #endregion

        #region Material

        public static bool CanEditMaterial(MaterialAssetItem asset)
        {
            return PlayAPI.GetMaterialInspector(asset.ComponentInformation).Item2 != null;
        }

        public static (MaterialAsset.MaterialAsset, MaterialAssetInspector) MaterialInspectorFor(MaterialAssetItem asset)
        {
            return PlayAPI.GetMaterialInspector(asset.ComponentInformation);
        }

        public static List<(string, Action<string>)> GetMaterialType()
        {
            return PlayAPI.GetMaterialType();
        }

        private static readonly Dictionary<string, PlayAPI.MaterialAssetInformation> materialsAvailable = new();

        /// <summary>
        /// Asks the PlayAPI to get all Material information
        /// </summary>
        private static void PullMaterialAssetInformation()
        {
            materialsAvailable.Clear();
            foreach (PlayAPI.MaterialAssetInformation info in PlayAPI.GetMaterialAssets())
            {
                materialsAvailable.Add(info.id, info);
            }
        }

        /// <summary>
        /// Returns all Material Information got from the PlayAPI last time the Skecth pulled them.
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, PlayAPI.MaterialAssetInformation> GetMaterialAssets()
        {
            return materialsAvailable;
        }

        public static void DuplicateMaterialAsset(PlayAPI.MaterialAssetInformation information, string name)
        {
            PlayAPI.DuplicateMaterialAsset(information, name);
        }

        public static void DeleteMaterialAsset(PlayAPI.MaterialAssetInformation information)
        {
            PlayAPI.DeleteMaterialAsset(information);
        }

        #endregion

        #region Scriptable Object 

        public static List<(string, Action<string>)> GetScriptableObjectType()
        {
            return PlayAPI.GetScriptableObjectType();
        }

        private static readonly Dictionary<string, PlayAPI.ScriptableObjectAssetInformation> scriptableObjectsAvailable = new();

        /// <summary>
        /// Asks the PlayAPI to get all ScriptableObject information
        /// </summary>
        private static void PullScriptableObjectAssetInformation()
        {
            scriptableObjectsAvailable.Clear();
            foreach (PlayAPI.ScriptableObjectAssetInformation info in PlayAPI.GetScriptableObjectAssets())
            {
                scriptableObjectsAvailable.Add(info.id, info);
            }
        }

        /// <summary>
        /// Returns all ScriptableObject Information got from the PlayAPI last time the Skecth pulled them.
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, PlayAPI.ScriptableObjectAssetInformation> GetScriptableObjectAssets()
        {
            return scriptableObjectsAvailable;
        }

        public static (ScriptableObjectAsset.ScriptableObjectAsset, ScriptableObjectAssetInspector) ScriptableObjectInspectorFor(ScriptableObjectAssetItem asset)
        {
            return PlayAPI.GetScriptableObjectInspector(asset.ComponentInformation);
        }

        public static bool CanEditScriptableObject(ScriptableObjectAssetItem asset)
        {
            return PlayAPI.GetScriptableObjectInspector(asset.ComponentInformation).Item2 != null;
        }

        public static void DuplicateScriptableObjectAsset(PlayAPI.ScriptableObjectAssetInformation information, string name)
        {
            PlayAPI.DuplicateScriptableObjectAsset(information, name);
        }

        public static void DeleteScriptableObjectAsset(PlayAPI.ScriptableObjectAssetInformation information)
        {
            PlayAPI.DeleteScriptableObjectAsset(information);
        }
        #endregion

        #region ServerSettings

        public static void GetUMI3DSettings(out IUMI3DManagementService.UMI3DServerSettings settings)
        {
            PlayAPI.GetUMI3DServerSettings(out settings);
        }

        public static void SetUMI3DSettings(IUMI3DManagementService.UMI3DServerSettings settings)
        {
            PlayAPI.SetUMI3DServerSettings(settings);

            areServerSettingsSaved = !(string.IsNullOrEmpty(settings.domain));
        }

        public static void SetDefaultUMI3DSettings(IUMI3DManagementService.UMI3DServerSettings settings)
        {
            PlayAPI.SetDefaultUMI3DServerSettings(settings);
        }

        public static void LaunchUMI3D()
        {
            PlayAPI.LaunchUMI3D();
        }

        public static void StopUMI3D()
        {
            PlayAPI.StopUMI3D();
        }

        #endregion

        #region Factory

        /// <summary>
        /// Notify that the Authentification popup has been closed.
        /// </summary>
        public static void OnFactoryAuthenticationEndeed()
        {
            PlayAPI.OnFactoryAuthenticationEndeed();
        }

        public static (string name, string url) GetDefaultFactoryUrl()
        {
            return PlayAPI.GetDefaultFactoryUrl();
        }

        public static void Register(string url, string email, string username, string password)
        {
            TwinPlayer.Instance.Register(url, email, username, password, null, null);
        }

        public static void Authenticate(string url, string login, string password)
        {
            PlayAPI.Authenticate(url, login, password);
        }

        public static void Authenticate(string userName = null)
        {
            PlayAPI.Authenticate(userName);
        }

        public static void GetProjectList(Action<List<Project>> onSuccess, Action<string> onFailure)
        {
            PlayAPI.GetProjectList(onSuccess, onFailure);
        }

        public static void GetScenarioList(Project project, Action<List<Scenario>> onSuccess, Action<string> onFailure)
        {
            PlayAPI.GetScenarioList(project, onSuccess, onFailure);
        }

        public static void GetAddonList(Action<List<Addon.AddonMemory>> onSuccess, Action<string> onFailure)
        {
            PlayAPI.GetAddonList(onSuccess, onFailure);
        }

        public static void GetAddonListFromPath(List<string> paths, Action<List<Addon.AddonMemory>> onSuccess, Action<string> onFailure)
        {
            PlayAPI.GetAddonListFromPath(paths, onSuccess, onFailure);
        }
        public static void GetAddon(Addon.AddonMemory addon, Action onSuccess, Action<string> onFailure)
        {
            PlayAPI.GetAddon(addon, onSuccess, onFailure);
        }

        public static void LoadScenario(Project project, Scenario scenario, Action<string> onFailure)
        {
            PlayAPI.LoadScenario(project, scenario, onFailure);
        }

        public static void NewScenario(Project project, string scenarioName, ProjectType type, List<Addon.AddonMemory> addonsToAdd, Action onSuccess, Action<string> onFailure)
        {
            PlayAPI.NewScenario(project, scenarioName, type, addonsToAdd, onSuccess, onFailure);
        }

        public static void SaveScenario(Action onSuccess, Action<string> onFailure)
        {
            PlayAPI.SaveScenario(onSuccess, onFailure);
        }

        public static void ExportToFactory(Action onSuccess, Action<string> onFailure)
        {
            PlayAPI.ExportToFactory(SketcherSave.Instance.Save(), onSuccess, onFailure);
        }

        public static void SaveAsScenario(string scenarioName, Action onSuccess, Action<string> onFailure)
        {
            PlayAPI.SaveAsScenario(scenarioName, SketcherSave.Instance.Save(), onSuccess, onFailure);
        }

        public static void ImportScenario(Project project, string scenarioName, string path, Action onSuccess, Action<string> onFailure)
        {
            PlayAPI.ImportScenario(project, scenarioName, path, onSuccess, onFailure);
        }

        public static void ImportScenario(Project project, Scenario scenario, string path, Action onSuccess, Action<string> onFailure)
        {
            PlayAPI.ImportScenario(project, scenario, path, onSuccess, onFailure);
        }

        public static bool IsScenarioNotExportedToFactory(Project project, Scenario scenario)
        {
            return PlayAPI.IsScenarioNotExportedToFactory(project, scenario);
        }

        public static bool IsFactory()
        {
            return PlayAPI.IsFactory();
        }

        public static bool IsConnected()
        {
            return PlayAPI.IsConnected();
        }

        public static void Disconnect()
        {
            PlayAPI.Disconnect();
        }

        public static FactoryAccountInformations GetFactoryAccountInformations()
        {
            return PlayAPI.GetFactoryAccountInformations();
        }

        #endregion

        #region Connector

        public static List<(string type, string label, ConnectorCreateFieldInspector creator)> GetConnectors()
        {
            return PlayAPI.GetConnectorsInfo();
        }

        private static void OnConnectorAdded(AbstractConnector connector)
        {
            onConnectorAdded.Invoke(connector);

            UIManager.Instance.DisplaySceneEditor();
        }

        /// <summary>
        /// Call the PlayAPI to create a new connector.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="path"></param>
        /// <param name="type"></param>
        public static void CreateConnector(string type, string id = "", string version = "", IConnectorCreationInfo creationInfo = null)
        {
            PlayAPI.CreateConnector(type, id, version, creationInfo);
        }

        /// <summary>
        /// Calls the PlayAPI to delete a connector;
        /// </summary>
        /// <param name="connector"></param>
        public static void DeleteConnector(AbstractConnector connector)
        {
            PlayAPI.DeleteConnector(connector);
        }
        #endregion

        #region Import local ressources
        public static void ImportFiles(List<ImportFileInfo> infos, Action onSuccess, Action onFailure)
        {
            PlayAPI.ImportFiles(infos, onSuccess, onFailure);
        }

        public static void UpdateResourceFile(ResourceInformation pResourceInformation, string pNewResourcePath, string pFormat, Action pOnSuccess = null)
        {
            PlayAPI.UpdateResourceFile(pResourceInformation, pNewResourcePath, pFormat, pOnSuccess);
        }

        public static void AreResourceFileCompatible(ResourceInformation pResourceInformation, string pNewResourcePath, string pFormat, Action pOnSuccess = null, Action<string> pOnVerificationFailed = null)
        {
            PlayAPI.AreResourceFileCompatible(pResourceInformation, pNewResourcePath, pFormat, pOnSuccess, pOnVerificationFailed);
        }

        public static bool IsExtensionLocallyLoadable(string extension)
        {
            return PlayAPI.IsExtensionLocallyLoadable(extension);
        }

        public static bool CanExtensionBeAMaterial(string extension)
        {
            return (extension.ToLower().CompareTo(".bundle") == 0);
        }

        public static bool IsExtensionALocalResource(string extension)
        {
            return PlayAPI.IsExtensionALocalResource(extension);
        }

        public static void DeleteResource(ResourceInformation resource)
        {
            PlayAPI.Delete(resource);
        }

        public static IEnumerable<Addon.AddonMemory> GetAddonsInScene()
        {
            return PlayAPI.GetAddonsInScene();
        }

        #endregion

        #region Getters

        /// <summary>
        /// Tries to get all the products owned by connector.
        /// </summary>
        public static void GetProducts(IPlmConnector connector, Action<List<ProductInformation>> onSuccess, Action<WebRequestError> onError)
        {
            PlayAPI.GetProducts(connector, onSuccess, onError);
        }

        /// <summary>
        /// Tries to get all the assets owned by selectedConnector. selectedConnected needs to implement IPAssetConnector.
        /// </summary>
        public static void GetAssets(IAssetConnector connector, Action<List<AssetInformation>> onSuccess, Action<WebRequestError> onError)
        {
            PlayAPI.GetAssets(connector, onSuccess, onError);
        }

        /// <summary>
        /// Tries to get all the componentAssets owned by selectedConnector. selectedConnected needs to implement IPAssetConnector.
        /// </summary>
        public static void GetComponentAssets(IAssetComponentConnector connector, Action<List<AssetComponentInformation>> onSuccess, Action<WebRequestError> onError)
        {
            PlayAPI.GetComponentAssets(connector, onSuccess, onError);
        }

        /// <summary>
        /// Get the list of DataSources from a connector.
        /// </summary>
        /// <param name="connectorId">The DataSource connector id.</param>
        /// <param name="onSuccess">Callback with the list of DataSources.</param>
        /// <param name="onError">Callback if an error occurs.</param>
        public static void GetDataSources(IDataSourceConnector connector, Action<WebRequestError> onError)
        {
            PlayAPI.GetDataSources(connector, (dataSources) =>
            {
                OnDataSourceLoaded?.Invoke(connector, dataSources);
            },
            onError);
        }

        /// <summary>
        /// Get the list of DataSources from a connector.
        /// </summary>
        /// <param name="connectorId">The DataSource connector id.</param>
        /// <param name="onSuccess">Callback with the list of DataSources.</param>
        /// <param name="onError">Callback if an error occurs.</param>
        public static void GetDataSources(string connectorId, Action<List<DataSource>> onSuccess, Action<WebRequestError> onError)
        {
            PlayAPI.GetDataSources(connectorId, (dataSources) =>
            {
                onSuccess.Invoke(dataSources);
            },
            onError);
        }

        public static DataSource GetDataSource(int id)
        {
            return PlayAPI.GetDataSource(id);
        }

        public static void GetThings(IIotConnector connector, Action<List<GenericThing>> onSuccess, Action<WebRequestError> onError)
        {
            PlayAPI.GetThings(connector, onSuccess, onError);
        }

        public static void GetThingProperties(GenericThing thing, System.Action onSuccess = null)
        {
            PlayAPI.GetThingProperties(thing, onSuccess,
            (e) =>
            {
                //TODO
            });
        }

        public static void GetThingProperties(int id, System.Action onSuccess = null)
        {
            PlayAPI.GetThingProperties(id, onSuccess,
            (e) =>
            {
                //TODO
            });
        }

        public static void GetDataSourceProperties(DataSource source, System.Action onSuccess = null)
        {
            PlayAPI.GetDataSourceProperties(source, onSuccess,
            (e) =>
            {
                //TODO
            });
        }

        public static void GetDataSuurceProperties(int id, System.Action onSuccess = null)
        {
            PlayAPI.GetDataSourceProperties(id, onSuccess,
            (e) =>
            {
                //TODO
            });
        }

        #endregion

        #region Loaders

        /// <summary>
        /// Asks the PlayerAPI to load a product.
        /// </summary>
        /// <param name="model"></param>
        public static void LoadProduct(ProductInformation productInformation, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1)
        {
            AbstractAssetLoader.LoadProduct(productInformation, spawnPosition, parent, childPosition);
        }

        public static void LoadAsset(AssetInformation assetInfo, Vector3 spawnPosition, AssetGraphPanel parent = null, int childPosition = -1)
        {
            AbstractAssetLoader.LoadAsset(assetInfo, spawnPosition, parent, childPosition);
        }

        public static void LoadResource(ResourceInformation resource, Action<AbstractAsset> onLoaded, Vector3 spawnPosition = new Vector3(), AssetGraphPanel parent = null, int childPosition = -1)
        {
            AbstractAssetLoader.LoadResource(resource, spawnPosition, parent, childPosition, null);
        }

        private static void OnAssetUpdated(ResourceInformation resourceInformation)
        {
            foreach (TwinAsset asset in TwinPlayer.Instance.GetAllAssets())
            {
                if (asset is GenericProduct product && product.productInformation.id == resourceInformation.ToProductInformation(asset.Connector).id)
                {
                    UpdateProductModel(product, resourceInformation);
                }
                else if (asset.assetInformation.id == resourceInformation.ToAssetInformation(asset.Connector).id)
                {
                    if (UIManager.Instance.inspectorPanel.CurrentGraphPanels.TryGetValue(asset.id, out AssetGraphPanel panel))
                    {
                        needPreview[asset.model.Id()] = true;
                        asset.needPreview = true;
                        OnAssetLoaded(asset, panel);
                    }
                }
            }
        }

        /// <summary>
        /// Called when a twinAsset is added to load its preview model in the viewport.
        /// </summary>
        /// <param name="twinAsset"></param>
        /// <param name="twinAssetPanel"></param>
        public static void OnAssetLoaded(TwinAsset twinAsset, AssetGraphPanel twinAssetPanel)
        {
            // Check if the object is a prefab.
            AbstractAssetPrefab prefab = twinAsset.GetComponent<AbstractAssetPrefab>();

            if (prefab != null)
            {
                TryToInitRenderer(twinAsset, twinAssetPanel, twinAsset is not GenericProduct);

                foreach (UMI3DModel model in prefab.models)
                {
                    if (!needPreview.ContainsKey(model.Id()) || needPreview[model.Id()])
                    {
                        if (prefab.PreviewInPrefab)
                        {
                            needPreview[model.Id()] = false;
                        }
                        else
                        {
                            LoadPreviewModel(model, twinAssetPanel, twinAsset is not GenericProduct);
                        }
                    }
                }
            }
            // If its not a prefab
            else if (twinAsset.model != null)
            {
                if (twinAsset.needPreview)
                    LoadPreviewModel(twinAsset.model, twinAssetPanel, twinAsset is not GenericProduct);
                else
                {
                    needPreview[twinAsset.model.Id()] = false;
                    TryToInitRenderer(twinAsset, twinAssetPanel, twinAsset is not GenericProduct);
                }
            }
        }

        /// <summary>
        /// Called when a part is added to load its preview model in the viewport.
        /// </summary>
        /// <param name="part"></param>
        /// <param name="partPanel"></param>
        public static void OnPartLoaded(GenericPart part, AssetGraphPanel partPanel)
        {
            if (part.model != null)
            {
                if ((!needPreview.ContainsKey(part.model.Id()) || needPreview[part.model.Id()]) && part.needPreview)
                {
                    LoadPreviewModel(part.model, partPanel, false);
                }
                else
                {
                    needPreview[part.model.Id()] = false;
                    TryToInitRenderer(part, partPanel, false);
                }
            }
            else if (part.subModel != null)
            {
                if ((!needPreview.ContainsKey(part.subModel.Id()) || needPreview[part.subModel.Id()]) && part.needPreview)
                {
                    LoadPreviewModel(part.subModel, partPanel, false);
                }
                else
                {
                    needPreview[part.subModel.Id()] = false;
                    TryToInitRenderer(part, partPanel, false);
                }
            }
            else
            {
                TryToInitRenderer(part, partPanel, false);
            }
        }

        /// <summary>
        /// Load a UMI3DModel preview in the scene.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="panel"></param>
        private static async void LoadPreviewModel(UMI3DModel model, AssetGraphPanel panel, bool searchRenderersInChildren)
        {
            UIManager.Instance.SetLoadingScreen("LoadPreviewModel", true);

            try
            {
                if (model == null)
                    return;

                if (needPreview.ContainsKey(model.Id()) && !needPreview[model.Id()])
                    return;

                (GameObject, bool) loadedObject = await UMI3DModelToGameObject(model);
                if (loadedObject.Item1 == null) return;

                panel.LoadPreviewModel(GameObject.Instantiate(loadedObject.Item1, model.transform), searchRenderersInChildren);

                needPreview[model.Id()] = false;
            }
            catch (Exception e)
            {
                needPreview[model.Id()] = true;
                Log("There was a problem loading the preview inside the SketchAPI.\n" + e.Message + "\n" + e.StackTrace, LOG_SEVERITY.Medium);
            }
            finally
            {
                UIManager.Instance.SetLoadingScreen("LoadPreviewModel", false);
            }
        }

        /// <summary>
        /// Load a UMI3DSubModel preview in the scene.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="panel"></param>
        private static async void LoadPreviewModel(UMI3DSubModel model, AssetGraphPanel panel, bool searchRenderersInChildren)
        {
            UIManager.Instance.SetLoadingScreen("LoadPreviewModel", true);

            try
            {
                if (model == null)
                    return;

                (GameObject, bool) loadedObject = await UMI3DModelToGameObject(model.parentModel);
                if (loadedObject.Item1 == null) return;

                panel.LoadPreviewModel(GameObject.Instantiate(loadedObject.Item1, model.transform), searchRenderersInChildren);
                if (loadedObject.Item1.activeInHierarchy && loadedObject.Item2)
                    GameObject.Destroy(loadedObject.Item1);

                needPreview[model.Id()] = false;
            }
            catch
            {
                needPreview[model.Id()] = true;
            }
            finally
            {
                UIManager.Instance.SetLoadingScreen("LoadPreviewModel", false);
            }
        }

        /// <summary>
        /// Inits the renderer of AssetGraphPanel when they don't need a LoadPreviewModel. (i.e. when the AssetGraphPanel is made with objects from Prefab).
        /// </summary>
        /// <param name="twinAsset"></param>
        /// <param name="panel"></param>
        private static void TryToInitRenderer(AbstractAsset asset, AssetGraphPanel panel, bool searchRenderersInChildren)
        {
            Renderer[] renderers;
            if (panel.type == GraphPanelType.Part)
                renderers = asset.GetComponents<Renderer>();
            else
                renderers = searchRenderersInChildren ? asset.GetComponentsInChildren<Renderer>(true) : asset.GetComponents<Renderer>();

            if (renderers.Length == 1)
            {
                Renderer rend = renderers.First();
                if (rend.materials.Length == 1 && rend.materials[0].shader.name == "Custom/Billboard")
                {
                    panel.Renderer = new Simple2DViewportRenderer(rend, panel);
                }
                else
                {
                    panel.Renderer = new SimpleViewportRenderer(rend, panel);
                }

                Debug.Assert(rend != null);
            }
            else if (renderers.Length > 1)
            {
                panel.Renderer = new MultiViewportRenderer(renderers.ToList(), panel);
            }

            if (panel.hasNewMaterialNotApplied)
                panel.ApplyStoredMaterial();
        }
        public static async Task<(GameObject, bool)> UMI3DModelToGameObject(UMI3DModel pModel)
        {
            FileDto fileToLoad = UMI3DEnvironmentLoader.AbstractParameters.ChooseVariant(
                pModel.objectModel.GetValue().variants.Select(resourceFile =>
                {
                    FileDto dto = resourceFile.ToDto();
                    if (resourceFile.isLocalFile)
                        dto.url = inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, resourceFile.path);

                    return dto;
                }).ToList());

            if (fileToLoad == null)
            {
                Log("Couldn't find any variant to load for " + pModel.name + ". You need to add a default format.", LOG_SEVERITY.Medium, false);
                return (null, false);
            }

            return (await FileDtoToGameObject(fileToLoad), fileToLoad.extension == ".bundle");
        }
        public static async Task<GameObject> FileDtoToGameObject(FileDto pFile)
        {
            IResourcesLoader loader = UMI3DEnvironmentLoader.AbstractParameters.SelectLoader(pFile.extension);
            if (loader == null)
                return null;

            object objectLoaded = await UMI3DResourcesManager.LoadFile(0, pFile, loader);
            if (objectLoaded is String scnerPath) // Bundle scene return a string 
            {
                (GameObject, UnityEngine.SceneManagement.Scene) scene = await BundleDtoLoader.LoadScene(scnerPath);
                AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(scene.Item2);
                while (!unloadOperation.isDone)
                    await UMI3DAsyncManager.Yield();
                return scene.Item1;
            }

            if (objectLoaded is AssetBundle assetBundle)
            {
                foreach (string assetName in assetBundle.GetAllAssetNames())
                {
                    object asset;
                    if (assetName != null && (asset = assetBundle.LoadAsset(assetName)) != null)
                    {
                        AssetBundleUnloadOperation op = assetBundle.UnloadAsync(false);

                        while (op.isDone)
                            await UMI3DAsyncManager.Yield();

                        return asset as GameObject;
                    }
                }

                foreach (string scenePath in assetBundle.GetAllScenePaths())
                {
                    if (scenePath != null && SceneManager.GetSceneByPath(scenePath) != null)
                    {
                        (GameObject, UnityEngine.SceneManagement.Scene) scene = await BundleDtoLoader.LoadScene(scenePath);
                        SceneManager.UnloadSceneAsync(scene.Item2);
                        return scene.Item1;
                    }
                }
            }

            return objectLoaded as GameObject;
        }

        public static void InformationLoadingFailed(string errorMessage)
        {
            OnInformationLoadingFailed?.Invoke("Error : Loading failed", errorMessage);
        }

        public static async void UpdateProductModel(GenericProduct pProduct, ResourceInformation pInformation)
        {
            var fileDto = new FileDto();
            fileDto.url = Path.Combine(Application.dataPath, UMI3DServer.dataPath, pInformation.formatPaths["default"]);
            fileDto.extension = System.IO.Path.GetExtension(pProduct.productInformation.file);

            IResourcesLoader loader = UMI3DEnvironmentLoader.AbstractParameters.SelectLoader(fileDto.extension);
            object o = await UMI3DResourcesManager.LoadFile(0, fileDto, loader);
            GameObject gameObject = o as GameObject;
            UpdatePartsModel(pProduct, gameObject.transform);
            if (gameObject.activeInHierarchy)
                GameObject.Destroy(gameObject);
        }

        public static void UpdatePartsModel(GenericProduct pProduct, Transform pNewItem)
        {
            GenericPart part = pProduct.parts.Where(p => p.name == pNewItem.name).ElementAt(0);
            MeshFilter MeshFilter = part.GetComponent<MeshFilter>();
            if (MeshFilter)
            {
                MeshFilter.mesh = pNewItem.GetComponent<MeshFilter>().mesh;
                part.GetComponent<MeshRenderer>().materials = pNewItem.GetComponent<MeshRenderer>().materials;
            }

            foreach (Transform item in pNewItem)
                UpdatePartsModel(pProduct, item);
        }

        #endregion

        #region Hierarchy modification

        public static void Move(AbstractAsset moved, AbstractAsset newParent, int newPosition, bool newUndoAction)
        {
            PlayAPI.Move(moved, newParent, true, newUndoAction, newPosition);
        }

        public static void Move(AbstractAsset moved, AbstractAsset newParent, bool newUndoAction)
        {
            PlayAPI.Move(moved, newParent, true, newUndoAction);
        }

        public static void Delete(TwinAsset asset)
        {
            PlayAPI.Delete(asset, true);
        }

        /// <summary>
        /// Asks the PlayAPI to hide the UMI3DModel of an AssetGraphPanel
        /// </summary>
        /// <param name="panel"></param>
        public static void Hide(AssetGraphPanel panel)
        {
            PlayAPI.Hide(panel.GetData());
        }

        public static void Show(AssetGraphPanel panel)
        {
            PlayAPI.Show(panel.GetData());
        }

        #endregion

        #region Modify Asset

        #region Create New

        public static void CreateNewAsset()
        {
            RetrievesAssets();
            if (currentItemsSelected.Count > 0)
            {
                SketchAPI.UnSelectAll();
                foreach (AbstractAsset asset in currentAssetSelected)
                {
                    AbstractAsset newAsset = PlayAPI.CreateNewAsset(asset);
                    AssetGraphPanel newAssetPanel = UIManager.Instance.inspectorPanel.FindPanel(newAsset.id);
                    newAssetPanel?.Select();
                    newAssetPanel?.GetParent()?.OpenFoldout();
                }
            }
            else
            {
                SketchAPI.UnSelectAll();
                AbstractAsset newAsset = PlayAPI.CreateNewAsset();
                AssetGraphPanel newAssetPanel = UIManager.Instance.inspectorPanel.FindPanel(newAsset.id);
                newAssetPanel?.Select();
                newAssetPanel?.GetParent()?.OpenFoldout();
            }
        }

        public static void DuplicateAssets()
        {
            Task _ = DuplicateAssetsAsync();
        }

        public static async Task DuplicateAssetsAsync()
        {
            if (CurrentItemsSelected.Count > 0)
            {
                UIManager.Instance.SetLoadingScreen("LoadAsset", true);
                List<AssetGraphPanel> assetsToDuplicate = new(CurrentItemsSelected);
                List<AbstractAsset> newAssets = await AbstractAssetDuplicator.DuplicateAssetsAsync(assetsToDuplicate);

                UIManager.Instance.SetLoadingScreen("LoadAsset", false);
                UnSelectAll();
                foreach (AbstractAsset a in newAssets)
                {
                    AssetGraphPanel panel = UIManager.Instance.inspectorPanel.FindPanel(a.id);
                    AssetGraphPanel parent = panel.GetParent();
                    panel?.Select();
                    parent?.OpenFoldout();
                }
            }
            else
            {
                Debug.LogError("No asset currently selected to duplicate. This should be impossible.");
            }
        }
        #endregion

        #region Properties

        public static void Rename(AbstractAsset asset, string name)
        {
            PlayAPI.Rename(asset, name);
        }

        public static void Rename(ResourceInformation info, string name)
        {
            PlayAPI.Rename(info, name);
        }

        public static void SetImmersiveOnly(bool value)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                PlayAPI.SetImmersiveOnly(panel.GetData(), value);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetImmersiveOnly(currentAssetSelected, value);
            }
        }

        public static void SetTraversable(bool value)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                PlayAPI.SetTraversable(panel.GetData(), value);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetTraversable(currentAssetSelected, value);
            }
        }

        public static void SetBlockingInteraction(bool value)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                PlayAPI.SetBlockingInteraction(panel.GetData(), value);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetBlockingInteraction(currentAssetSelected, value);
            }
        }

        public static void SetPartOfNavMesh(bool value)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                PlayAPI.SetPartOfNavMesh(panel.GetData(), value);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetPartOfNavMesh(currentAssetSelected, value);
            }
        }

        public static void SetIndicatorDisplay(bool value)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                PlayAPI.SetIndicatorDisplay(panel.GetData(), value);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetIndicatorDisplay(currentAssetSelected, value);
            }
        }

        public static void SetIndicatorDelta(AssetGraphPanel panel, Vector3 position, bool addUndoAction = false)
        {
            PlayAPI.SetIndicatorDelta(panel.GetData(), UIManager.RoundVector(position, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
        }

        public static void SetIndicatorDeltaX(float newX, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                AbstractAsset asset = panel.GetData();
                SetIndicatorDelta(panel, new Vector3((float)System.Math.Round(newX, UIManager.nbDigitForRoundAssetTransform), asset.IndicatorDelta.y, asset.IndicatorDelta.z), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetIndicatorDeltaX(currentAssetSelected, (float)System.Math.Round(newX, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        public static void SetIndicatorDeltaY(float newY, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                AbstractAsset asset = panel.GetData();
                SetIndicatorDelta(panel, new Vector3(asset.IndicatorDelta.x, (float)System.Math.Round(newY, UIManager.nbDigitForRoundAssetTransform), asset.IndicatorDelta.z), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetIndicatorDeltaY(currentAssetSelected, (float)System.Math.Round(newY, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        public static void SetIndicatorDeltaZ(float newZ, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                AbstractAsset asset = panel.GetData();
                SetIndicatorDelta(panel, new Vector3(asset.IndicatorDelta.x, asset.IndicatorDelta.y, (float)System.Math.Round(newZ, UIManager.nbDigitForRoundAssetTransform)), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetIndicatorDeltaZ(currentAssetSelected, (float)System.Math.Round(newZ, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        #endregion

        #region SetTransform

        public static void SetPosition(AssetGraphPanel panel, Vector3 position, bool addUndoAction = false)
        {
            PlayAPI.SetPosition(panel.GetData(), UIManager.RoundVector(position, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
        }

        /// <summary>
        /// Set the position of the whole selection.
        /// </summary>
        /// <param name="position"></param>
        public static void SetPosition(Vector3 position, bool addUndoAction)
        {
            RetrievesAssets();
            PlayAPI.SetPosition(currentAssetSelected, UIManager.RoundVector(position, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
        }

        public static void SetPositionX(float newX, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                SetPosition(panel, new Vector3((float)System.Math.Round(newX, UIManager.nbDigitForRoundAssetTransform), panel.Position.y, panel.Position.z), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetPositionX(currentAssetSelected, (float)System.Math.Round(newX, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        public static void SetPositionY(float newY, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                SetPosition(panel, new Vector3(panel.Position.x, (float)System.Math.Round(newY, UIManager.nbDigitForRoundAssetTransform), panel.Position.z), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetPositionY(currentAssetSelected, (float)System.Math.Round(newY, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        public static void SetPositionZ(float newZ, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                SetPosition(panel, new Vector3(panel.Position.x, panel.Position.y, (float)System.Math.Round(newZ, UIManager.nbDigitForRoundAssetTransform)), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetPositionZ(currentAssetSelected, (float)System.Math.Round(newZ, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        public static void SetRotation(Vector3 rotation, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
                SetRotation(currentItemsSelected[0], UIManager.RoundVector(rotation, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            else
            {
                RetrievesAssets();
                PlayAPI.SetRotation(currentAssetSelected, UIManager.RoundVector(rotation, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        private static void SetRotation(AssetGraphPanel panel, Vector3 rotation, bool addUndoAction)
        {
            PlayAPI.SetRotation(panel.GetData(), UIManager.RoundVector(rotation, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
        }

        public static void SetRotationEulerX(float newX, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                SetRotation(panel, new Vector3((float)System.Math.Round(newX, UIManager.nbDigitForRoundAssetTransform), panel.Rotation.y, panel.Rotation.z), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetRotationEulerX(currentAssetSelected, (float)System.Math.Round(newX, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        public static void SetRotationEulerY(float newY, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                SetRotation(panel, new Vector3(panel.Rotation.x, (float)System.Math.Round(newY, UIManager.nbDigitForRoundAssetTransform), panel.Rotation.z), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetRotationEulerY(currentAssetSelected, (float)System.Math.Round(newY, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        public static void SetRotationEulerZ(float newZ, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                SetRotation(panel, new Vector3(panel.Rotation.x, panel.Rotation.y, (float)System.Math.Round(newZ, UIManager.nbDigitForRoundAssetTransform)), addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.SetRotationEulerZ(currentAssetSelected, (float)System.Math.Round(newZ, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
            }
        }

        public static void SetScale(AssetGraphPanel panel, Vector3 scale, bool addUndoAction)
        {
            PlayAPI.SetScale(panel.GetData(), UIManager.RoundVector(scale, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
        }

        public static void SetScaleX(float newX, bool addUndoAction)
        {
            RetrievesAssets();
            PlayAPI.SetScaleX(currentAssetSelected, (float)System.Math.Round(newX, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
        }

        public static void SetScaleY(float newY, bool addUndoAction)
        {
            RetrievesAssets();
            PlayAPI.SetScaleY(currentAssetSelected, (float)System.Math.Round(newY, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
        }

        public static void SetScaleZ(float newZ, bool addUndoAction)
        {
            RetrievesAssets();
            PlayAPI.SetScaleZ(currentAssetSelected, (float)System.Math.Round(newZ, UIManager.nbDigitForRoundAssetTransform), addUndoAction);
        }

        #endregion

        #region Gizmo

        public static void Move(Vector3 delta, bool isGlobal = false, bool addUndoAction = false)
        {
            if (currentItemsSelected.Count == 1)
            {
                AssetGraphPanel panel = currentItemsSelected[0];
                Move(panel, delta, isGlobal, addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.Move(currentAssetSelected, delta, addUndoAction);
            }
        }

        private static void Move(AssetGraphPanel panel, Vector3 delta, bool isGlobal, bool addUndoAction)
        {
            PlayAPI.Move(panel.GetData(), delta, isGlobal, addUndoAction);
        }

        /// <summary>
        /// Ask the PlayAPI to rotate the selected object(s).
        /// </summary>
        /// <param name="delta"></param>
        /// <param name="isGlobal"></param>
        public static void Rotate(Vector3 delta, Vector3 barycentre, bool isGlobal, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                PlayAPI.Rotate(currentItemsSelected[0].GetData(), delta, barycentre, isGlobal, addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.Rotate(currentAssetSelected, delta, barycentre, addUndoAction);
            }
        }

        public static void Scale(Vector3 delta, bool addUndoAction)
        {
            if (currentItemsSelected.Count == 1)
            {
                Scale(currentItemsSelected[0], delta, addUndoAction);
            }
            else
            {
                RetrievesAssets();
                PlayAPI.Scale(currentAssetSelected, delta, GizmoManager.Instance.gizmo.transform.position, addUndoAction);
            }
        }

        private static void Scale(AssetGraphPanel panel, Vector3 delta, bool addUndoAction)
        {
            PlayAPI.Scale(panel.GetData(), delta, addUndoAction);

        }

        #endregion

        #endregion

        #region Save/Load/New

        public static void Save(Action<string> onSuccess, Action<string> onFailure)
        {
            PlayAPI.Save(SketcherSave.Instance.Save(), onSuccess, onFailure);
        }

        public static void SaveAs(string fileName, Action<string> onSuccess, Action<string> onFailure)
        {
            PlayAPI.SaveAs(fileName, SketcherSave.Instance.Save(), onSuccess, onFailure);
        }

        public static void Load(string fileName)
        {
            PlayAPI.Load(fileName);
        }

        public static void New(ProjectType type)
        {
            PlayAPI.New(type);
        }

        public static string GetExtension(ProjectType type)
        {
            return PlayAPI.GetExtension(type);
        }

        public static void CloseProject()
        {
            PlayAPI.CloseProject();
        }

        public static void CloseDreamtime()
        {
            PlayAPI.CloseDreamtime();
        }

        public static void RestoreUnsavedLocalFile()
        {
            PlayAPI.RestoreUnsavedLocalFile();
        }

        public static void DeleteUnsavedLocalFile()
        {
            PlayAPI.DeleteUnsavedLocalFile();
        }

        public static void RetryCheckUnsavedLocalFile()
        {
            PlayAPI.RetryCheckUnsavedLocalFile();
        }

        public static void DeleteLocalSave(Scenario scenario, Project project)
        {
            PlayAPI.DeleteLocalSave(scenario, project);
        }

        /// <summary>
        /// Gets the current state of the project.
        /// </summary>
        /// <param name="loadingSave"></param>
        /// <param name="onSuccess"></param>
        /// <param name="onError"></param>
        public static void GetCurrentDTMSaveFile(string loadingSave, Action<FileListToUpload> onSuccess, Action<string> onError)
        {
            PlayAPI.GetCurrentDTMSaveFile(loadingSave, SketcherSave.Instance.Save(), onSuccess, onError);
        }

        public static void GetCurrentDTMSaveFile(string loadingSave, Action<byte[]> onSuccess, Action<string> onError)
        {
            PlayAPI.GetCurrentDTMSaveFile(loadingSave, SketcherSave.Instance.Save(), onSuccess, onError);
        }

        #endregion

        #region Components

        private static readonly Dictionary<string, PlayAPI.ComponentInformation> componentsAvailable = new();

        /// <summary>
        /// Asks the PlayAPI to get all components information
        /// </summary>
        private static void PullComponentsInformation()
        {
            componentsAvailable.Clear();
            foreach (PlayAPI.ComponentInformation info in PlayAPI.GetComponents())
            {
                if (componentsAvailable.ContainsKey(info.type))
                {
                    Debug.LogError($"A component with name {info.type} already exists, it should not happen.");
                    continue;
                }

                componentsAvailable.Add(info.type, info);
            }
        }

        /// <summary>
        /// Returns all components Information got from the PlayAPI last time the Skecth pulled them.
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, PlayAPI.ComponentInformation> GetComponents()
        {
            if (componentsAvailable.Count == 0)
            {
                //Debug.Log("Error");
            }
            else
            {

            }

            return componentsAvailable;
        }

        /// <summary>
        /// Return all component instantiated.
        /// </summary>
        /// <returns>(componentId, component name; componentType, asset label which has the component)</returns>
        public static IEnumerable<(AbstractComponent component, string componentName, Type type, string assetName)> GetComponentInstances()
        {
            return PlayAPI.GetComponentInstances();
        }

        #region Isolable

        public static bool isIsolateModeOn = false;

        public static void ToogleIsolate()
        {
            if (isIsolateModeOn)
                UnIsolate();
            else
                Isolate();
        }

        private static void Isolate()
        {
            RetrievesAssets();
            if (currentItemsSelected.Count > 0)
            {
                PlayAPI.Isolate(currentAssetSelected);
                isIsolateModeOn = true;
            }
        }

        private static void UnIsolate()
        {
            PlayAPI.UnIsolate();
            isIsolateModeOn = false;
        }

        public static void SetIsIsolable(bool value)
        {
            if (CurrentItemsSelected.Count == 1)
            {
                PlayAPI.SetIsAlwaysVisible(SketchAPI.CurrentItemsSelected[0].GetData(), value);
            }
            else if (CurrentItemsSelected.Count > 1)
            {
                RetrievesAssets();
                PlayAPI.SetIsAlwaysVisible(currentAssetSelected, value);
            }
        }

        #endregion

        /// <summary>
        /// Asks the PlayAPI a to add a component to an Asbtract Asset.
        /// </summary>
        /// <param name="componentInfo"></param>
        /// <param name="twinAsset"></param>
        public static void AddComponent(Connector.AssetComponentInformation componentInfo, AbstractAsset asset)
        {
            PlayAPI.AddComponent(componentInfo, asset);
        }

        /// <summary>
        /// Asks the PlayAPI to add several components to to an Asbtract Asset.
        /// </summary>
        /// <param name="componentInfos"></param>
        /// <param name="asset"></param>
        public static void AddComponents(List<Connector.AssetComponentInformation> componentInfos, AbstractAsset asset)
        {
            foreach (AssetComponentInformation component in componentInfos)
                PlayAPI.AddComponent(component, asset);
        }

        /// <summary>
        /// Asks the PlayAPI a to add a component to several Asbtract Assets.
        /// </summary>
        /// <param name="componentInfo"></param>
        /// <param name="assets"></param>
        public static void AddComponent(Connector.AssetComponentInformation componentInfo, List<AbstractAsset> assets)
        {
            PlayAPI.AddComponent(componentInfo, assets);
        }

        /// <summary>
        /// Asks the PlayAPI a to add several components to several Asbtract Assets.
        /// </summary>
        /// <param name="componentName"></param>
        /// <param name="assets"></param>
        public static void AddComponents(List<Connector.AssetComponentInformation> componentInfos, List<AbstractAsset> assets)
        {
            foreach (AssetComponentInformation component in componentInfos)
                PlayAPI.AddComponent(component, assets);
        }

        /// <summary>
        /// Ask the PlayAPI fo information about the component to set the inspector.
        /// </summary>
        /// <param name="component">Component from which you need informations.</param>
        /// <returns>The information message from the component.</returns>
        public static AbstractComponentMessage GetComponentInformation(AbstractComponent component)
        {
            return PlayAPI.GetComponentInformation(component);
        }

        /// <summary>
        /// Ask the PlayAPI to send a message to a Component.
        /// </summary>
        /// <param name="message">The message to send.</param>
        /// <param name="component">The component concerned by the message.</param>
        public static void SendMessageToComponent(AbstractComponentMessage message, AbstractComponent component, bool addUndoAction)
        {
            PlayAPI.SendMessageToComponent(message, component, addUndoAction);

        }

        public static void SendMessageToComponents(AbstractComponentMessage message, List<AbstractComponent> components, bool addUndoAction)
        {
            PlayAPI.SendMessageToComponents(message, components, addUndoAction);
        }

        /// <summary>
        /// Ask PlayAPI to remove a Component from an AssetGraphPanel.
        /// </summary>
        /// <param name="component"></param>
        public static void RemoveComponent(AssetGraphPanel panel, AbstractComponent component)
        {
            PlayAPI.RemoveComponent(component, panel.GetData());
        }

        #endregion

        #region DataSource

        public static void AddDataSource(AbstractAsset asset, DataSource data)
        {
            PlayAPI.AddDataSource(asset, data);
        }

        public static void RemoveDataSource(AbstractAsset asset, DataSource data)
        {
            PlayAPI.RemoveDataSource(asset, data);
        }

        #endregion

        #region Layers

        public static void CreateLayer(string name)
        {
            PlayAPI.CreateLayer(name);
        }

        public static IEnumerable<Layer> GetLayers()
        {
            return PlayAPI.GetAllLayers();
        }

        public static void RenameLayer(Layer layer, string name)
        {
            PlayAPI.RenameLayer(layer, name);
        }

        public static void RemoveLayer(Layer layer)
        {
            PlayAPI.RemoveLayer(layer);
        }

        #endregion

        #region Tools 

        /// <summary>
        /// Asks the PlayAPI to get all components that can be added to the scene.
        /// </summary>
        /// <returns>List of component that can be created.</returns>
        public static List<PlayAPI.ToolInformation> GetTools()
        {
            return PlayAPI.GetTools();
        }

        #endregion

        #region Process Operations/Events

        /// <summary>
        /// Returns all possible operations in the project        
        /// </summary>
        /// <returns>(operation.id, operation.name)</returns>
        [Obsolete("Deprecated feature : will be removed in 2.11. Obsolete since graph refacto")]
        public static List<(string, string)> GetAllOperations()
        {
            return PlayAPI.GetAllOperations();
        }

        [Obsolete("Deprecated feature : will be removed in 2.11. Obsolete since graph refacto")]
        public static List<(string, string)> GetAllEvents()
        {
            return new();
        }

        #endregion

        #region Undo / Redo

        public static void Undo()
        {
            PlayAPI.Undo();
        }

        public static void Redo()
        {
            PlayAPI.Redo();
        }

        public static void AddUndo()
        {
            PlayAPI.AddSketcherUndo();
        }

        public static bool HasUndo()
        {
            return PlayAPI.HasUndo();
        }

        public static bool HasRedo()
        {
            return PlayAPI.HasRedo();
        }

        #endregion

        #endregion

    }
}
