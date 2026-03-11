using DigitalTwinMaker;
using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Factory;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.ScriptableObjectAsset;
using Gfi.Utils.Json;
using Intraverse.Back.Component;
using Intraverse.Back.Portal;
using Intraverse.EventModule.Common;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using umi3d.edk;
using UnityEngine;
using UnityEngine.Events;

public class ProjectTypeEvent : UnityEvent<ProjectType> { }
public class ConnectorEvent : UnityEvent<AbstractConnector> { }
public class ResourceEvent : UnityEvent<ResourceInformation> { }
public class ThingEvent : UnityEvent<GenericThing> { }
public class TopicEvent : UnityEvent<GenericTopic> { }
public class UMI3DServerSettingsEvent : UnityEvent<IUMI3DManagementService.UMI3DServerSettings> { }

public class UMI3DAuthenticationRequiredEvent : UnityEvent<bool, bool, bool, string> { }

public class LockViewRequired : UnityEvent<bool, bool> { }

public class UndoRedoChangedEvent : UnityEvent<bool, int, int> { }

public struct ImportFileInfo
{
    public string path;
    public ResourceInformation.RESOURCETYPE type;
    public bool isPublic;
    public string formatFolder;
    public string fileDestination;
    public bool needName;
    public string newName;

    public ImportFileInfo(string path, ResourceInformation.RESOURCETYPE type, bool isPublic, string formatFolder, string fileDestination)
    {
        this.path = path;
        this.type = type;
        this.isPublic = isPublic;
        this.formatFolder = formatFolder;
        this.fileDestination = fileDestination;
        this.needName = false;
        this.newName = "";
    }

    public ImportFileInfo(string path, ResourceInformation.RESOURCETYPE type, bool isPublic, string formatFolder, string fileDestination, string newName)
    {
        this.path = path;
        this.type = type;
        this.isPublic = isPublic;
        this.formatFolder = formatFolder;
        this.fileDestination = fileDestination;
        this.needName = true;
        this.newName = newName;
    }
}
public class MaterialEvent : UnityEvent<MaterialAsset> { }
public class ScriptableObjectEvent : UnityEvent<ScriptableObjectAsset> { }

public class ComponentEvent : UnityEvent<AbstractComponent> { }
public class JsonEntityEvent : UnityEvent<JsonEntity> { }
public class LayerEvent : UnityEvent<Layer> { }
public class ViewEvent : UnityEvent<View> { }
public class ViewNodeEvent : UnityEvent<ViewNode> { }
public class ConsoleLogEvent : UnityEvent<DTMLog, bool> { }

public class LoadingProgressEvent : UnityEvent<string, float> { }

public class PlayAPI
{
    public static UnityEvent onProjectLoadStarted = new();
    public static ProjectTypeEvent onProjectLoadFinished = new();
    public static UnityEvent onProjectLoadDiffStarted = new();
    public static UnityEvent onProjectLoadDiffFinished = new();
    public static UnityEvent<string> onLoadStarted = new();
    public static UnityEvent<string> onLoadFinished = new();

    public static UnityEvent onStartUnsavedLocalDiffs = new();

    public static UMI3DAuthenticationRequiredEvent onFactoryAuthenticationRequired = new();
    public static UnityEvent onFactoryAuthenticationSuccess = new();
    public static UnityEvent onFactoryAuthenticationFailure = new();

    public static UnityEvent onFactoryAuthenticationEndeed = new();

    public static LockViewRequired onlockViewRequired = new();

    public static UnityEvent<Dreamtime.Security.LicenseReason> onLicenseRequired = new();
    public static UnityEvent<Dreamtime.Security.LicenseReason> onLicenseUpdated = new();

    public static UnityEvent onConnectorTypeModified = new();
    public static ConnectorEvent onConnectorAdded = new();
    public static ConnectorEvent onConnectorDeleted = new();
    public static ConnectorEvent onAddonUpdated = new();

    public static ResourceEvent onResourceAdded = new();
    public static ResourceEvent onResourceModified = new();
    public static ResourceEvent onResourceDeleted = new();

    public static UnityEvent onMultiEditionStart = new();
    public static UnityEvent onMultiEditionEnd = new();

    public static UnityEvent<AbstractAsset> onAssetAdded = new();
    public static UnityEvent<int, AbstractComponent> onAssetComponentAdded = new();
    public static UnityEvent<int, AbstractComponent> onAssetComponentRemoved = new();
    public static UnityEvent<int, int> onAssetPositionAsChildModified = new();
    public static UnityEvent<int, string> onAssetLabelModified = new();
    public static UnityEvent<int, bool> onAssetAlwaysVisibleModified = new();
    public static UnityEvent<int, bool> onAssetFailedToLoadModified = new();
    public static UnityEvent<int, umi3d.common.Vector3Dto> onAssetPositionModified = new();
    public static UnityEvent<int, umi3d.common.Vector3Dto> onAssetRotationModified = new();
    public static UnityEvent<int, umi3d.common.Vector3Dto> onAssetScaleModified = new();
    public static UnityEvent<int, bool> onAssetImmersiveOnlyModified = new();
    public static UnityEvent<int, bool> onAssetTraversableModified = new();
    public static UnityEvent<int, bool> onAssetBlockingInteractionModified = new();
    public static UnityEvent<int, bool> onAssetPartOfNavMeshModified = new();

    public static UnityEvent<int, bool> onAssetIndicatorDisplayModified = new();
    public static UnityEvent<int, Vector3> onAssetIndicatorDeltaModified = new();
    public static UnityEvent<int, bool> onAssetVisibleModified = new();
    public static UnityEvent<int, bool> onAssetMaterialOverrideStateModified = new();
    public static UnityEvent<MaterialAsset> onAssetMaterialCreated = new();
    public static UnityEvent<MaterialAsset> onAssetMaterialDestroyed = new();
    public static UnityEvent<ScriptableObjectAsset> onAssetScriptableObjectCreated = new();
    public static UnityEvent<ScriptableObjectAsset> onAssetScriptableObjectDestroyed = new();
    public static UnityEvent<int, MaterialOverrider> onAssetMaterialAdded = new();
    public static UnityEvent<int, MaterialOverrider> onAssetMaterialRemoved = new();
    public static UnityEvent<int, Vector3> onAssetPositionTransformModifiableModified = new();
    public static UnityEvent<int, Vector3> onAssetRotationTransformModifiableModified = new();
    public static UnityEvent<int, bool> onAssetScaleTransformModifiableModified = new();
    public static UnityEvent<int, int, int> onAssetAddChild = new();
    public static UnityEvent<int, int> onAssetRemoveChild = new();
    public static UnityEvent<int, int, int> onAssetParentChanged = new();
    public static UnityEvent<int, DataSource> onAssetDataSourceAdded = new();
    public static UnityEvent<int, DataSource> onAssetDataSourceRemoved = new();
    public static UnityEvent<int, IConnector> onAssetConnectorModified = new();
    public static UnityEvent<int> onProductFullyLoaded = new();
    public static UnityEvent<int> onAssetRemoved = new();
    public static UnityEvent<ResourceInformation> onAssetUpdated = new ();

    public static ComponentEvent onComponentAdded = new();
    public static ComponentEvent onComponentModified = new();
    public static ComponentEvent onComponentRemoved = new();

    public static MaterialEvent onMaterialModified = new();
    public static ScriptableObjectEvent onScriptableObjectModified = new();

    public static UMI3DServerSettingsEvent onUMI3DServerSettingsChanged = new();
    public static UnityEvent onUMI3DLaunched = new();
    public static UnityEvent onUMI3DStopped = new();

    public static LayerEvent onLayerAdded = new();
    public static LayerEvent onLayerModified = new();
    public static LayerEvent onLayerRemoved = new();

    public static ViewEvent onViewAdded = new();
    public static ViewEvent onViewModified = new();
    public static ViewEvent onViewRemoved = new();

    //Process Editor
    public static ViewNodeEvent onViewNodeAdded = new();
    public static ViewNodeEvent onViewNodeModified = new();
    public static ViewNodeEvent onViewNodeRemoved = new();

    public static ConsoleLogEvent onConsoleLog = new();

    public static UnityEvent onSketcherUndo = new();
    public static UnityEvent onSketcherRedo = new();
    public static UndoRedoChangedEvent onUndoRedoChanged = new();

    public static LoadingProgressEvent onLoadingProgress = new();

    public static JsonEntityEvent onUILoaded = new();

    public static UnityEvent onReset = new();

    #region Event calls

    /// <summary>
    /// Function called when the loading of a project starts. Will call all onLoadStarted events.
    /// </summary>
    internal static void OnProjectLoadStarted()
    {
        try
        {
            onProjectLoadStarted.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnLoadStarted Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when the loading of a project finishes. Will call all onLoadFinished events.
    /// </summary>
    internal static void OnProjectLoadFinished(ProjectType type)
    {
        try
        {
            onProjectLoadFinished.Invoke(type);
        }
        catch (Exception e)
        {
            Debug.LogError("OnLoadFinished Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when the loading of a project diff starts. Will call all onLoadDiffStarted events.
    /// </summary>
    internal static void OnProjectLoadDiffStarted()
    {
        try
        {
            onProjectLoadDiffStarted.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnLoadDiffStarted Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when the loading of a project diff finishes. Will call all onLoadDiffFinished events.
    /// </summary>
    internal static void OnProjectLoadDiffFinished()
    {
        try
        {
            onProjectLoadDiffFinished.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnLoadDiffFinished Exception : \n" + e.StackTrace);
        }
    }

    public static void OnStartUnsavedLocalDiffs()
    {
        try
        {
            onStartUnsavedLocalDiffs.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnStartUnsavedLocalDiffs Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when a loading starts.
    /// </summary>
    public static void OnLoadStarted(string reason)
    {
        try
        {
            onLoadStarted?.Invoke(reason);
        }
        catch (Exception e)
        {
            Debug.LogError("OnLoadStarted Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when a loading starts.
    /// </summary>
    public static void OnLoadFinished(string reason)
    {
        try
        {
            onLoadFinished?.Invoke(reason);
        }
        catch (Exception e)
        {
            Debug.LogError("OnLoadFinished Exception : \n" + e.StackTrace);
        }
    }

    public static void OnFactoryAuthenticationRequired(bool connectToFactory, bool canSwith, bool canClose, string message)
    {
        onFactoryAuthenticationRequired.Invoke(connectToFactory, canSwith, canClose, message);
    }

    public static void OnFactoryAuthenticationSuccess()
    {
        onFactoryAuthenticationSuccess.Invoke();
    }

    public static void LockView(bool lockView, bool displayLogo)
    {
        onlockViewRequired.Invoke(lockView, displayLogo);
    }

    /// <summary>
    /// Notify that the Authentification popup has been closed.
    /// </summary>
    public static void OnFactoryAuthenticationEndeed()
    {
        onFactoryAuthenticationEndeed?.Invoke();
    }

    public static void OnFactoryAuthenticationFailure()
    {
        onFactoryAuthenticationFailure.Invoke();
    }

    internal static void OnLicenseRequired(Dreamtime.Security.LicenseReason reason)
    {
        onLicenseRequired.Invoke(reason);
    }

    internal static void OnLicenseUpdate(Dreamtime.Security.LicenseReason reason)
    {
        onLicenseUpdated.Invoke(reason);
    }

    /// <summary>
    /// Function called when a multi edition starts. Will call all onMultiEditionStart events.
    /// </summary>
    public static void OnMultiEditionStart()
    {
        try
        {
            onMultiEditionStart.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnMultiEditionStart Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when a multi edition ends. Will call all onMultiEditionEnd events.
    /// </summary>
    public static void OnMultiEditionEnd()
    {
        try
        {
            onMultiEditionEnd.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnMultiEditionEnd Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function Call when a type of connector is added or removed in the project.
    /// </summary>
    public static void OnConnectorTypeModified()
    {
        try
        {
            onConnectorTypeModified.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnConnectorTypeModified Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when a connector is added to the backend. Will call all onConnectorAdded events.
    /// </summary>
    /// <param name="connector">Connector added.</param>
    public static void OnConnectorAdded(AbstractConnector connector)
    {
        try
        {
            onConnectorAdded.Invoke(connector);
        }
        catch (Exception e)
        {
            Debug.LogError("OnConnectorAdded " + connector.GetName() + " Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when a connector is deleted on the backend. Will call all onConnectorDeleted events.
    /// </summary>
    /// <param name="connector">Connector deleted.</param>
    public static void OnConnectorDeleted(AbstractConnector connector)
    {
        try
        {
            onConnectorDeleted.Invoke(connector);
        }
        catch (Exception e)
        {
            Debug.LogError("OnConnectorDeleted Exception : \n" + e.StackTrace);
        }
    }

    /// <summary>
    /// Function called when a connector is deleted on the backend. Will call all onConnectorDeleted events.
    /// </summary>
    /// <param name="connector">Connector deleted.</param>
    public static void OnAddonAdded(AbstractConnector connector)
    {
        try
        {
            onAddonUpdated.Invoke(connector);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAddonAdded Exception : \n" + e.StackTrace);
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a Resource is added to the backend. Will call all onResourceAdded events.
    /// </summary>
    /// <param name="resource">Resource added.</param>
    public static void OnResourceAdded(ResourceInformation resource)
    {
        try
        {
            onResourceAdded.Invoke(resource);
        }
        catch (Exception e)
        {
            Debug.LogError("OnResourceAdded Exception :");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a Resource is modified to the backend. Will call all onResourceModified events.
    /// </summary>
    /// <param name="resource">Resource modified.</param>
    public static void OnResourceModified(ResourceInformation resource)
    {
        try
        {
            onResourceModified.Invoke(resource);
        }
        catch (Exception e)
        {
            Debug.LogError("OnResourceModified Exception :");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a Resource is deleted on the backend. Will call all onResourceRemoved events.
    /// </summary>
    /// <param name="resource">Resource deleted.</param>
    public static void OnResourceDeleted(ResourceInformation resource)
    {
        try
        {
            onResourceDeleted.Invoke(resource);
        }
        catch (Exception e)
        {
            Debug.LogError("OnResourceDeleted Exception :");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when an AbstractAsset is added to the hierarchy. Will call all onAssetAdded events.
    /// </summary>
    /// <param name="obj">AbstractAsset added.</param>
    public static void OnAssetAdded(AbstractAsset obj)
    {
        try
        {
            onAssetAdded.Invoke(obj);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    public static void OnAssetComponentAdded(AbstractAsset asset, AbstractComponent component)
    {
        try
        {
            onAssetComponentAdded?.Invoke(asset.id, component);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    public static void OnAssetComponentRemoved(AbstractAsset asset, AbstractComponent component)
    {
        try
        {
            onAssetComponentRemoved?.Invoke(asset.id, component);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    public static void OnAssetPositionAsChildModified(AbstractAsset asset)
    {
        try
        {
            onAssetPositionAsChildModified?.Invoke(asset.id, asset.GetPositionAsChild());
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    public static void OnAssetLabelModified(AbstractAsset asset)
    {
        try
        {
            onAssetLabelModified?.Invoke(asset.id, asset.Label);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetLabelModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetAlwaysVisibleModified(AbstractAsset asset)
    {
        try
        {
            onAssetAlwaysVisibleModified?.Invoke(asset.id, asset.IsAlwaysVisible);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetAlwaysVisibleModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetFailedToLoadModified(AbstractAsset asset)
    {
        try
        {
            onAssetFailedToLoadModified?.Invoke(asset.id, asset.FailedToLoad);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetFailedToLoadModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetPositionModified(AbstractAsset asset)
    {
        try
        {
            onAssetPositionModified?.Invoke(asset.id, asset.Position.Dto());
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetPositionModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetRotationModified(AbstractAsset asset)
    {
        try
        {
            onAssetRotationModified?.Invoke(asset.id, asset.Rotation.Dto());
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetRotationModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetScaleModified(AbstractAsset asset)
    {
        try
        {
            onAssetScaleModified?.Invoke(asset.id, asset.Scale.Dto());
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetScaleModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetImmersiveOnlyModified(AbstractAsset asset)
    {
        try
        {
            onAssetImmersiveOnlyModified?.Invoke(asset.id, asset.ImmersiveOnly);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetImmersiveOnlyModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetTraversableModified(AbstractAsset asset)
    {
        try
        {
            onAssetTraversableModified?.Invoke(asset.id, asset.Traversable);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetTraversableModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetBlockingInteractionModified(AbstractAsset asset)
    {
        try
        {
            onAssetTraversableModified?.Invoke(asset.id, asset.BlockingInteraction);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetTraversableModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetPartOfNavMeshModified(AbstractAsset asset)
    {
        try
        {
            onAssetPartOfNavMeshModified?.Invoke(asset.id, asset.PartOfNavMesh);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetPartOfNavMeshModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetIndicatorDisplayModified(AbstractAsset asset)
    {
        try
        {
            onAssetIndicatorDisplayModified?.Invoke(asset.id, asset.IndicatorDisplay);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetIndicatorDisplayModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetIndicatorDeltaModified(AbstractAsset asset)
    {
        try
        {
            onAssetIndicatorDeltaModified?.Invoke(asset.id, asset.IndicatorDelta);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetIndicatorDeltaModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetVisibleModified(AbstractAsset asset)
    {
        try
        {
            onAssetVisibleModified?.Invoke(asset.id, asset.IsVisible());
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetVisibleModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetMaterialOverrideStateModified(AbstractAsset asset, bool state)
    {
        try
        {
            onAssetMaterialOverrideStateModified?.Invoke(asset.id, state);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetMaterialOverrideStateModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetMaterialAdded(AbstractAsset asset, MaterialOverrider material)
    {
        try
        {
            onAssetMaterialAdded?.Invoke(asset.id, material);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetMaterialAdded Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetMaterialRemoved(AbstractAsset asset, MaterialOverrider material)
    {
        try
        {
            onAssetMaterialRemoved?.Invoke(asset.id, material);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetMaterialRemoved Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetPositionTransformModifiableModified(AbstractAsset asset)
    {
        try
        {
            onAssetPositionTransformModifiableModified?.Invoke(asset.id, asset.IsTransformPositionModifiable());
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetPositionTransformModifiableModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetRotationTransformModifiableModified(AbstractAsset asset)
    {
        try
        {
            onAssetRotationTransformModifiableModified?.Invoke(asset.id, asset.IsTransformRotationModifiable());
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetRotationTransformModifiableModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetScaleTransformModifiableModified(AbstractAsset asset)
    {
        try
        {
            onAssetScaleTransformModifiableModified?.Invoke(asset.id, asset.IsTransformScaleModifiable());
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetScaleTransformModifiableModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetAddChild(AbstractAsset asset, AbstractAsset newChild)
    {
        try
        {
            onAssetAddChild?.Invoke(asset.id, newChild.id, newChild.GetPositionAsChild());
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetAddChild Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetRemoveChild(AbstractAsset asset, AbstractAsset newChild)
    {
        try
        {
            onAssetRemoveChild?.Invoke(asset.id, newChild.id);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetRemoveChild Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetParentChanged(AbstractAsset asset, AbstractAsset newParent)
    {
        try
        {
            onAssetParentChanged?.Invoke(asset.id, (newParent ?? TwinPlayer.Instance.root.GetComponent<AbstractAsset>()).id, asset.GetPositionAsChild());
        }
        catch (Exception e)
        {
            Debug.LogError("onAssetParentChanged Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetDataSourceAdded(AbstractAsset asset, DataSource dataSource)
    {
        try
        {
            onAssetDataSourceAdded?.Invoke(asset.id, dataSource);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetDataSourceAdded Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetDataSourceRemoved(AbstractAsset asset, DataSource dataSource)
    {
        try
        {
            onAssetDataSourceRemoved?.Invoke(asset.id, dataSource);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetDataSourceRemoved Exception");
            Debug.LogException(e);
        }
    }

    public static void OnAssetConnectorModified(AbstractAsset asset, IConnector connector)
    {
        try
        {
            onAssetConnectorModified?.Invoke(asset.id, connector);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetConnectorModified Exception");
            Debug.LogException(e);
        }
    }

    public static void OnProductFullyLoaded(GenericProduct product)
    {
        try
        {
            onProductFullyLoaded.Invoke(product.id);
        }
        catch (Exception e)
        {
            Debug.LogError("OnProductFullyLoaded Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a AbstractAsset is removed of the hierarchy. Will call all onAssetRemoved events.
    /// </summary>
    /// <param name="asset">AbstractAsset removed.</param>
    public static void OnAssetRemoved(AbstractAsset asset)
    {
        try
        {
            onAssetRemoved.Invoke(asset.id);
        }
        catch (Exception e)
        {
            Debug.LogError("OnAssetRemoved Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a AbstractComponent is added to an Asset. Will call all onComponentAdded events.
    /// </summary>
    /// <param name="component">AbstractComponent added.</param>
    public static void OnComponentAdded(AbstractComponent component)
    {
        try
        {
            onComponentAdded.Invoke(component);
        }
        catch (Exception e)
        {
            Debug.LogError("OnComponentAdded Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a AbstractComponent is modified to an Asset. Will call all onComponentModified events.
    /// </summary>
    /// <param name="component">AbstractComponent modified.</param>
    public static void OnComponentModified(AbstractComponent component)
    {
        try
        {
            onComponentModified.Invoke(component);
        }
        catch (Exception e)
        {
            Debug.LogError("OnComponentModified Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a AbstractComponent is removed to an Asset. Will call all onComponentRemoved events.
    /// </summary>
    /// <param name="component">AbstractComponent removed.</param>
    public static void OnComponentRemoved(AbstractComponent component)
    {
        try
        {
            onComponentRemoved.Invoke(component);
        }
        catch (Exception e)
        {
            Debug.LogError("OnComponentRemoved Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a MaterialAsset is modified to an Asset. Will call all onMaterialModified events.
    /// </summary>
    /// <param name="material">MaterialAsset modified.</param>
    public static void OnMaterialModified(DigitalTwinMaker.MaterialAsset.MaterialAsset material)
    {
        try
        {
            onMaterialModified?.Invoke(material);
        }
        catch (Exception e)
        {
            Debug.LogError("OnMaterialModified Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a ScriptableObjectAsset is modified to an Asset. Will call all onScriptableObjectModified events.
    /// </summary>
    /// <param name="scriptableObject">ScriptableObjectAsset modified.</param>
    public static void OnScriptableObjectModified(ScriptableObjectAsset scriptableObject)
    {
        try
        {
            onScriptableObjectModified?.Invoke(scriptableObject);
        }
        catch (Exception e)
        {
            Debug.LogError("onScriptableObjectModified Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when the settings of the UMI3D server are changed. Will call all onUMI3DServerSettingsChanged events.
    /// </summary>
    /// <param name="signaling">New signaling of the UMI3D server.</param>
    /// <param name="room">New room of the UMI3D server.</param>
    /// <param name="name">New name of the UMI3D server.</param>
    public static void OnUMI3DServerSettingsChanged(IUMI3DManagementService.UMI3DServerSettings settings)
    {
        try
        {
            onUMI3DServerSettingsChanged.Invoke(settings);
        }
        catch (Exception e)
        {
            Debug.LogError("OnUMI3DServerSettingsChanged Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a Layer is added. Will call all onLayerAdded events.
    /// </summary>
    /// <param name="layer">Layer added.</param>
    public static void OnLayerAdded(Layer layer)
    {
        try
        {
            onLayerAdded.Invoke(layer);
        }
        catch (Exception e)
        {
            Debug.LogError("OnLayerAdded Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a Layer is modified. Will call all onLayerModified events.
    /// </summary>
    /// <param name="layer">Layer modified.</param>
    public static void OnLayerModified(Layer layer)
    {
        try
        {
            onLayerModified.Invoke(layer);
        }
        catch (Exception e)
        {
            Debug.LogError("OnLayerModified Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a Layer is removed. Will call all onLayerRemoved events.
    /// </summary>
    /// <param name="layer">Layer removed.</param>
    public static void OnLayerRemoved(Layer layer)
    {
        try
        {
            onLayerRemoved.Invoke(layer);
        }
        catch (Exception e)
        {
            Debug.LogError("OnLayerRemoved Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a View is added. Will call all onViewAdded events.
    /// </summary>
    /// <param name="view">View added.</param>
    public static void OnViewAdded(View view)
    {
        try
        {
            onViewAdded.Invoke(view);
        }
        catch (Exception e)
        {
            Debug.LogError("OnViewAdded Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a View is modified. Will call all onViewModified events.
    /// </summary>
    /// <param name="view">View modified.</param>
    public static void OnViewModified(View view)
    {
        try
        {
            onViewModified.Invoke(view);
        }
        catch (Exception e)
        {
            Debug.LogError("OnViewModified Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a View is removed. Will call all onViewRemoved events.
    /// </summary>
    /// <param name="view">View removed.</param>
    public static void OnViewRemoved(View view)
    {
        try
        {
            onViewRemoved.Invoke(view);
        }
        catch (Exception e)
        {
            Debug.LogError("OnViewRemoved Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a ViewNode is added. Will call all onViewNodeAdded events.
    /// </summary>
    /// <param name="viewNode">ViewNode added.</param>
    public static void OnViewNodeAdded(ViewNode viewNode)
    {
        try
        {
            onViewNodeAdded.Invoke(viewNode);
        }
        catch (Exception e)
        {
            Debug.LogError("OnViewNodeAdded Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a ViewNode is modified. Will call all onViewNodeModified events.
    /// </summary>
    /// <param name="viewNode">ViewNode modified.</param>
    public static void OnViewNodeModified(ViewNode viewNode)
    {
        try
        {
            onViewNodeModified.Invoke(viewNode);
        }
        catch (Exception e)
        {
            Debug.LogError("OnViewNodeModified Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a ViewNode is removed. Will call all onViewNodeRemoved events.
    /// </summary>
    /// <param name="viewNode">ViewNode removed.</param>
    public static void OnViewNodeRemoved(ViewNode viewNode)
    {
        try
        {
            onViewNodeRemoved.Invoke(viewNode);
        }
        catch (Exception e)
        {
            Debug.LogError("OnViewNodeRemoved Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when the UMI3D server is launched. Will call all onUMI3DLaunched events.
    /// </summary>
    public static void OnUMI3DLaunched()
    {
        try
        {
            onUMI3DLaunched.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnUMI3DLaunched Exception :");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when the UMI3D server is stopped. Will call all onUMI3DStopped events.
    /// </summary>
    public static void OnUMI3DStopped()
    {
        try
        {
            onUMI3DStopped.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnUMI3DStopped Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a Console Log is logged. Will call all onConsoleLog events.
    /// </summary>
    /// <param name="log">The logged log.</param>
    /// <param name="popUp">The log message need to be also in a pop-up.</param>
    public static void OnConsoleLog(DTMLog log, bool popUp)
    {
        try
        {
            onConsoleLog.Invoke(log, popUp);
        }
        catch (Exception e)
        {
            Debug.LogError("OnConsoleLog Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when an Undo is called, and the action to undo is from the sketcher. Will call all onSketcherUndo events.
    /// </summary>
    public static void OnSketcherUndo()
    {
        try
        {
            onSketcherUndo.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnSketcherUndo Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when a Redo is called, and the action to redo is from the sketcher. Will call all onSketcherRedo events.
    /// </summary>
    public static void OnSketcherRedo()
    {
        try
        {
            onSketcherRedo.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnSketcherRedo Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when the Undo Redo manager is changed. Will call all onUndoRedoChanged events.
    /// </summary>
    public static void OnUndoRedoChanged(bool canUndoRedo, int undoCount, int redoCount)
    {
        try
        {
            onUndoRedoChanged.Invoke(canUndoRedo, undoCount, redoCount);
        }
        catch (Exception e)
        {
            Debug.LogError("OnUndoRedoChanged Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when there is a progress information on a loading. Will call all onLoadingProgress events.
    /// </summary>
    public static void OnLoadingProgress(string info, float percentage)
    {
        try
        {
            onLoadingProgress.Invoke(info, percentage);
        }
        catch (Exception e)
        {
            Debug.LogError("OnLoadingProgress Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when an UMI3D scene is loaded. Provides the UISave back to the UI.
    /// </summary>
    /// <param name="entity">UISave</param>
    public static void OnUILoaded(JsonEntity entity)
    {
        try
        {
            onUILoaded.Invoke(entity);
        }
        catch (Exception e)
        {
            Debug.LogError("OnUILoaded Exception");
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Function called when the project is reset. Will call all onReset events.
    /// </summary>
    public static void OnReset()
    {
        try
        {
            TwinPlayer.Instance.ServiceProvider.GetService<IInternalEventController>().Clear();

            onReset.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnReset Exception : \n");
            Debug.LogException(e);
        }
    }

    #endregion

    #region Misc

    public static void CancelLoading()
    {
        TwinPlayer.Instance.factoryAuthenticator.CancelLoading();
    }

    #endregion

    #region Factory Related

    public static (string name, string url) GetDefaultFactoryUrl()
    {
        return (PortalAuthenticator.DEFAULT_URL_NAME, PortalAuthenticator.DEFAULT_URL);
    }

    public static void Register(string url, string email, string username, string password)
    {
        TwinPlayer.Instance.Register(url, email, username, password, null, null);
    }

    public static void Authenticate(string url, string login, string password)
    {
        TwinPlayer.Instance.Authenticate(url, login, password, null, null);
    }

    public static void Authenticate(string userName)
    {
        TwinPlayer.Instance.Authenticate(userName);
    }

    public static void GetProjectList(Action<List<Project>> onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.GetProjectList(onSuccess, onFailure);
    }

    public static void GetScenarioList(Project project, Action<List<Scenario>> onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.GetScenarioList(project, onSuccess, onFailure);
    }

    public static void GetAddonList(Action<List<Addon.AddonMemory>> onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.GetAddonList(onSuccess, onFailure);
    }

    public static void GetAddon(Addon.AddonMemory addon, Action onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.GetAddon(addon, onSuccess, onFailure);
    }

    public static void GetAddonListFromPath(List<string> paths, Action<List<Addon.AddonMemory>> onSuccess, Action<string> onFailure)
    {
        Dreamtime.Modding.Import.AddonImporter.ReadAddon(paths, onSuccess, onFailure);
    }

    public static void LoadScenario(Project project, Scenario scenario, Action<string> onFailure)
    {
        TwinPlayer.Instance.LoadScenario(project, scenario, onFailure);
    }

    public static void NewScenario(Project project, string scenarioName, ProjectType type, List<Addon.AddonMemory> addonsToAdd, Action onSuccess, Action<string> onFailure)
    {
        Action s = () =>
        {
            foreach (Addon.AddonMemory addon in addonsToAdd)
                ConnectorCreator.CreateConnector(typeof(Dreamtime.Modding.Import.Addon).ToString(), addon.addon.name, addon.version.version, new Dreamtime.Modding.Import.AddonCreatorInfo(addon.localPath));

            onSuccess?.Invoke();
        };

        TwinPlayer.Instance.NewScenario(project, scenarioName, type, addonsToAdd, s, onFailure);
    }

    public static void SaveScenario(Action onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.SaveScenario(onSuccess, onFailure);
    }

    public static void ExportToFactory(JsonEntity UISave, Action onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.ExportToFactory(UISave, onSuccess, onFailure);
    }

    public static void SaveAsScenario(string scenarioName, JsonEntity UISave, Action onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.SaveAsScenario(scenarioName, UISave, onSuccess, onFailure);
    }

    public static void ImportScenario(Project project, string scenarioName, string path, Action onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.ImportScenario(project, scenarioName, path, onSuccess, onFailure);
    }

    public static void ImportScenario(Project project, Scenario scenario, string path, Action onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.ImportScenario(project, scenario, path, onSuccess, onFailure);
    }

    public static bool IsScenarioNotExportedToFactory(Project project, Scenario scenario)
    {
        return TwinPlayer.Instance.HasNotExportedDiffs(project, scenario, out _);
    }

    public static bool IsFactory()
    {
        return TwinPlayer.Instance.IsFactory();
    }

    public static bool IsConnected()
    {
        return TwinPlayer.Instance.IsConnected();
    }

    public static void Disconnect()
    {
        TwinPlayer.Instance.factoryAuthenticator.Disconnect();
    }

    public static FactoryAccountInformations GetFactoryAccountInformations()
    {
        return TwinPlayer.Instance.factoryAuthenticator.GetAccountInformations();
    }

    #endregion

    #region Connector related

    /// <summary>
    /// Get all the connectors that can be created.
    /// </summary>
    /// <returns>List of (type, label) of the connectors that can be created.</returns>
    public static List<(string type, string label, ConnectorCreateFieldInspector creator)> GetConnectorsInfo()
    {
        var connectors = new List<(string, string, ConnectorCreateFieldInspector)>();

        List<Type> lst = TwinPlayer.GetEnumerableOfConnectors();

        var map = new Dictionary<Type, ConnectorCreateFieldInspector>();
        foreach (Type connector in TwinPlayer.GetEnumerableOfType<ConnectorCreateFieldInspector>())
            foreach (object attribute in connector.GetCustomAttributes(false))
                if (attribute is ConnectorCreateField ConnectorCreatorAttribute)
                    map[ConnectorCreatorAttribute.type] = (ConnectorCreateFieldInspector)Activator.CreateInstance(connector);

        foreach (Type type in lst)
        {
            string label = "";
            ConnectorCreateFieldInspector inspector = null;
            bool ignore = false;
            foreach (object attribute in type.GetCustomAttributes(false))
                if (attribute is ConnectorAttribute connectorAttribute)
                {
                    label = connectorAttribute.Label;
                    if (connectorAttribute.HideInCreationMenu)
                    {
                        ignore = true;
                        break;
                    }
                }

            if (ignore)
                continue;

            if (label == "")
            {
                label = TwinPlayer.AddSpacesToSentence(type.ToString(), true);
            }

            if (map.ContainsKey(type))
            {
                inspector = map[type];
            }

            connectors.Add((type.ToString(), label, inspector));
        }

        return connectors;
    }

    /// <summary>
    /// Create a new connector.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="domain"></param>
    /// <param name="type"></param>
    /// <param name="id"></param>
    /// <param name="version"></param>
    /// <param name="appKey"></param>
    public static void CreateConnector(string type, string id = "", string version = "", IConnectorCreationInfo creationInfo = null)
    {
        AbstractConnector c = ConnectorCreator.CreateConnector(type, id, version, creationInfo);
        if (c != null)
            UndoRedoManager.AddUndo(new ConnectorCreationUndoRedoAction(c));
    }

    /// <summary>
    /// Delete a connector.
    /// </summary>
    /// <param name="connector">Connector to delete.</param>
    public static void DeleteConnector(AbstractConnector connector)
    {
        if (connector != null)
            UndoRedoManager.AddUndo(new ConnectorDeletionUndoRedoAction(connector));

        ConnectorManager.Instance.DeleteConnector(connector);
    }

    /// <summary>
    /// Get the products of a connector.
    /// </summary>
    /// <param name="connector">Connector to get the products from.</param>
    /// <param name="onSuccess">On Success function, what to do with the list of products.</param>
    /// <param name="onError">On Error function, what to do when an error appears.</param>
    public static void GetProducts(IPlmConnector connector, Action<List<ProductInformation>> onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(connector.GetProducts(onSuccess, onError));
    }

    /// <summary>
    /// Load a product to the scene.
    /// </summary>
    /// <param name="information">Product to load.</param>
    /// <param name="onProductLoaded">Callback when the product is loaded.</param>
    /// <param name="position">Facultative position of the product on the scene.</param>
    /// <param name="parent"> Facultative parent of the loaded product.</param>
    public static void LoadProduct(ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, Vector3 position = new Vector3(), AbstractAsset parent = null, int childPosition = -1, int id = -1)
    {
        ConnectorManager.StartCoroutine(
            ((IPlmConnector)information.connector).LoadProduct(
                (parent == null) ? TwinPlayer.Instance.root : parent.transform,
                information,
                (GenericProduct product) =>
                {
                    Transaction transaction = TransactionHelper.Create(true);

                    transaction.AddIfNotNull(product.SetPosition(position));

                    TransactionHelper.Dispatch(transaction);

                    if (childPosition > -1)
                        product.SetPositionAsChild(childPosition);

                    UndoRedoManager.AddUndo(new AssetLoadUndoRedoAction(product));

                    onProductLoaded?.Invoke(product);
                },
                (GenericProduct product) =>
                {
                    if (product != null)
                        UndoRedoManager.AddUndo(new AssetLoadUndoRedoAction(product));

                    onLoadFailed?.Invoke(product);
                }, id));
    }

    /// <summary>
    /// Download a Product's resources
    /// </summary>
    /// <param name="information">Product to download</param>
    /// <param name="onProductDownloaded">Callback when the product is downloaded</param>
    /// <param name="onDownloadFailed">Callback when the download failed</param>
    public static void DownloadProduct(DownloadableProductInformation information, Action onProductDownloaded, Action onDownloadFailed)  // UNDO/REDO TODO
    {
        ConnectorManager.StartCoroutine(
            ((IPlmConnector)information.connector).DownloadProduct(
                information,
                    onProductDownloaded,
                onDownloadFailed));
    }
    /// <summary>
    /// Delete a Product's resources
    /// </summary>
    /// <param name="information">Product to delete</param>
    /// <param name="onProductDownloaded">Callback when the product is deleted</param>
    /// <param name="onDownloadFailed">Callback when the deletion failed</param>
    public static void DeleteProduct(DownloadableProductInformation information, Action onProductDownloaded, Action onDownloadFailed)  // UNDO/REDO TODO
    {
        ConnectorManager.StartCoroutine(
            ((IPlmConnector)information.connector).DeleteProduct(
                information,
                    onProductDownloaded,
                onDownloadFailed));
    }
    /// <summary>
    /// Update a Product's resources
    /// </summary>
    /// <param name="information">Product to update</param>
    /// <param name="onProductDownloaded">Callback when the product is updated</param>
    /// <param name="onDownloadFailed">Callback when the update failed</param>
    public static void UpdateProduct(DownloadableProductInformation information, Action onProductDownloaded, Action onDownloadFailed)  // UNDO/REDO TODO
    {
        ConnectorManager.StartCoroutine(
            ((IPlmConnector)information.connector).UpdateProduct(
                information,
                    onProductDownloaded,
                onDownloadFailed));
    }

    /// <summary>
    /// Get the assets of a connector.
    /// </summary>
    /// <param name="connector">Connector to get the assets from.</param>
    /// <param name="onSuccess">On Success function, what to do with the list of assets.</param>
    /// <param name="onError">On Error function, what to do when an error appears.</param>
    public static void GetAssets(IAssetConnector connector, Action<List<AssetInformation>> onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(connector.GetAssets(onSuccess, onError));
    }

    /// <summary>
    /// Get the assets of a connector.
    /// </summary>
    /// <param name="connector">Connector to get the assets from.</param>
    /// <param name="onSuccess">On Success function, what to do with the list of assets.</param>
    /// <param name="onError">On Error function, what to do when an error appears.</param>
    public static void GetComponentAssets(IAssetComponentConnector connector, Action<List<AssetComponentInformation>> onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(connector.GetComponents(onSuccess, onError));
    }

    /// <summary>
    /// Load an asset to the scene.
    /// </summary>
    /// <param name="information">Asset to load.</param>
    /// <param name="onProductLoaded">Callback when the asset is loaded.</param>
    /// <param name="position">Facultative position of the asset on the scene.</param>
    /// <param name="parent"> Facultative parent of the loaded asset.</param>
    public static void LoadAsset(AssetInformation information, Action<TwinAsset> onAssetLoaded, Action<TwinAsset> onLoadFailed, Vector3 position = new Vector3(), AbstractAsset parent = null, int childPosition = -1, int id = -1)
    {
        if (information == null)
        {
            AbstractAsset newAsset = CreateNewAsset(parent, id);

            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(newAsset.SetPosition(position));

            TransactionHelper.Dispatch(transaction);

            if (childPosition > -1)
                newAsset.SetPositionAsChild(childPosition);

            UndoRedoManager.AddUndo(new AssetLoadUndoRedoAction(newAsset));

            onAssetLoaded?.Invoke(newAsset as TwinAsset);
        }
        else
        {
            ConnectorManager.StartCoroutine(
                ((IAssetConnector)information.connector).LoadAsset(
                    (parent == null) ? TwinPlayer.Instance.root : parent.transform,
                    information,
                    (TwinAsset asset) =>
                    {
                        Transaction transaction = TransactionHelper.Create(true);

                        transaction.AddIfNotNull(asset.SetPosition(position));

                        TransactionHelper.Dispatch(transaction);

                        if (childPosition > -1)
                            asset.SetPositionAsChild(childPosition);

                        UndoRedoManager.AddUndo(new AssetLoadUndoRedoAction(asset));

                        onAssetLoaded?.Invoke(asset);
                    },
                    (TwinAsset asset) =>
                    {
                        if (asset != null)
                            UndoRedoManager.AddUndo(new AssetLoadUndoRedoAction(asset));

                        onLoadFailed?.Invoke(asset);
                    }, id));
        }
    }

    /// <summary>
    /// Get the list of DataSources from a connector.
    /// </summary>
    /// <param name="connector">The DataSource connector.</param>
    /// <param name="onSuccess">Callback with the list of DataSources.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetDataSources(IDataSourceConnector connector, Action<List<DataSource>> onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(connector.GetDataSources(onSuccess, onError));
    }

    /// <summary>
    /// Get the list of DataSources from a connector.
    /// </summary>
    /// <param name="connectorId">The DataSource connector id.</param>
    /// <param name="onSuccess">Callback with the list of DataSources.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetDataSources(string connectorId, Action<List<DataSource>> onSuccess, Action<WebRequestError> onError)
    {
        if (ConnectorManager.Instance.GetConnector(connectorId) is not IDataSourceConnector connector)
            onError?.Invoke(WebRequestError.WrongCredentials);
        else
            ConnectorManager.StartCoroutine(connector.GetDataSources(onSuccess, onError));
    }

    /// <summary>
    /// Load the DataSource's DataEntries.
    /// </summary>
    /// <param name="dataSource">The DataSource from which to get the DataEntries.</param>
    /// <param name="onSuccess">Callback when the DataEntries are loaded inside the DataSource.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetDataSourceProperties(DataSource dataSource, Action onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(((IDataSourceConnector)dataSource.connector).GetDataSourceProperties(dataSource, onSuccess, onError));
    }

    /// <summary>
    /// Load the DataSource's DataEntries.
    /// </summary>
    /// <param name="dataSourceId">The DataSource's id from which to get the DataEntries.</param>
    /// <param name="onSuccess">Callback when the DataEntries are loaded inside the DataSource.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetDataSourceProperties(int dataSourceId, Action onSuccess, Action<WebRequestError> onError)
    {
        DataSource dataSource = TwinPlayer.Instance.GetDataSource(dataSourceId);

        if (dataSource != null)
            ConnectorManager.StartCoroutine(((IDataSourceConnector)dataSource.connector).GetDataSourceProperties(dataSource, onSuccess, onError));
        else
            onError.Invoke(WebRequestError.FailedToAnalyze);
    }

    /// <summary>
    /// Get the DataSource's DataEntry value.
    /// </summary>
    /// <param name="dataSource">DataSource's DataEntry.</param>
    /// <param name="dataEntry">The DataEntry from which to refresh the value.</param>
    /// <param name="onSuccess">Callback when the value is refreshed inside the DataEntry.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetDataSourcePropertyValue(DataSource dataSource, DataEntry dataEntry, Action onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(((IDataSourceConnector)dataSource.connector).GetDataSourcePropertyValue(dataSource, dataEntry, onSuccess, onError));
    }

    /// <summary>
    /// Get the DataSource's DataEntry value.
    /// </summary>
    /// <param name="dataSourceId">DataSourceId's DataEntry.</param>
    /// <param name="dataEntry">The DataEntry from which to refresh the value.</param>
    /// <param name="onSuccess">Callback when the value is refreshed inside the DataEntry.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetDataSourcePropertyValue(int dataSourceId, DataEntry dataEntry, Action onSuccess, Action<WebRequestError> onError)
    {
        DataSource dataSource = TwinPlayer.Instance.GetDataSource(dataSourceId);

        if (dataSource != null)
            ConnectorManager.StartCoroutine(((IDataSourceConnector)dataSource.connector).GetDataSourcePropertyValue(dataSource, dataEntry, onSuccess, onError));
        else
            onError.Invoke(WebRequestError.FailedToAnalyze);
    }

    /// <summary>
    /// Get the list of Things from a connector.
    /// </summary>
    /// <param name="connector">The Thing connector.</param>
    /// <param name="onSuccess">Callback with the list of Things.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetThings(IIotConnector connector, Action<List<GenericThing>> onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(connector.GetThings(onSuccess, onError));
    }

    /// <summary>
    /// Load the Thing's Topics.
    /// </summary>
    /// <param name="thing">The Thing from which to get the Topics.</param>
    /// <param name="onSuccess">Callback when the Topics are loaded inside the Thing.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetThingProperties(GenericThing thing, Action onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(((IIotConnector)thing.connector).GetThingProperties(thing, onSuccess, onError));
    }

    /// <summary>
    /// Load the Thing's Topics.
    /// </summary>
    /// <param name="thingId">The Thing's id from which to get the Topics.</param>
    /// <param name="onSuccess">Callback when the Topics are loaded inside the Thing.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetThingProperties(int thingId, Action onSuccess, Action<WebRequestError> onError)
    {
        if (TwinPlayer.Instance.GetDataSource(thingId) is GenericThing thing)
            ConnectorManager.StartCoroutine(((IIotConnector)thing.connector).GetThingProperties(thing, onSuccess, onError));
        else
            onError.Invoke(WebRequestError.FailedToAnalyze);
    }

    /// <summary>
    /// Get the Things's Topic value.
    /// </summary>
    /// <param name="thing">Thing's Topic.</param>
    /// <param name="topic">The Topic from which to refresh the value.</param>
    /// <param name="onSuccess">Callback when the value is refreshed inside the Topic.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetThingPropertyValue(GenericThing thing, GenericTopic topic, Action onSuccess, Action<WebRequestError> onError)
    {
        ConnectorManager.StartCoroutine(((IIotConnector)thing.connector).GetThingPropertyValue(thing, topic, onSuccess, onError));
    }

    /// <summary>
    /// Get the Things's Topic value.
    /// </summary>
    /// <param name="thingId">ThingId's Topic.</param>
    /// <param name="topic">The Topic from which to refresh the value.</param>
    /// <param name="onSuccess">Callback when the value is refreshed inside the Topic.</param>
    /// <param name="onError">Callback if an error occurs.</param>
    public static void GetThingPropertyValue(int thingId, GenericTopic topic, Action onSuccess, Action<WebRequestError> onError)
    {
        if (TwinPlayer.Instance.GetDataSource(thingId) is GenericThing thing)
            ConnectorManager.StartCoroutine(((IIotConnector)thing.connector).GetThingPropertyValue(thing, topic, onSuccess, onError));
        else
            onError.Invoke(WebRequestError.FailedToAnalyze);
    }

    /// <summary>
    /// Get a DataSource by its id.
    /// </summary>
    /// <param name="id">Id of the dataSource</param>
    /// <returns></returns>
    public static DataSource GetDataSource(int id)
    {
        return TwinPlayer.Instance.GetDataSource(id);
    }

    public static IEnumerable<Addon.AddonMemory> GetAddonsInScene()
    {
        return TwinPlayer.Instance.GetAddonsInScene();
    }

    #endregion

    #region Local Library related

    /// <summary>
    /// Load a Resource to the scene.
    /// </summary>
    /// <param name="resource">Resource to load.</param>
    /// <param name="onLoaded">Callback when the resource is loaded.</param>
    /// <param name="position">Facultative position of the resource on the scene.</param>
    /// <param name="parent"> Facultative parent of the loaded resource.</param>
    public static void LoadResource(ResourceInformation resource, Action<AbstractAsset> onLoaded, Action<AbstractAsset> onFailed, Vector3 position = new Vector3(), AbstractAsset parent = null, int childPosition = -1, int id = -1)
    {
        LocalLibrary.Instance.LoadResource(
            (parent == null) ? TwinPlayer.Instance.root : parent.transform,
            resource,
            (AbstractAsset obj) =>
            {
                Transaction transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(obj.SetPosition(position));

                TransactionHelper.Dispatch(transaction);

                if (childPosition > -1)
                    obj.SetPositionAsChild(childPosition);

                UndoRedoManager.AddUndo(new AssetLoadUndoRedoAction(obj));

                onLoaded?.Invoke(obj);
            },
            (AbstractAsset obj) =>
            {
                if (obj != null)
                    UndoRedoManager.AddUndo(new AssetLoadUndoRedoAction(obj));

                onFailed?.Invoke(obj);
            }, id);
    }

    /// <summary>
    /// Import a file to the local library.
    /// </summary>
    /// <param name="path">Path to the file to copy.</param>
    /// <param name="type">Type of resource.</param>
    /// <param name="fileDestination">Destination inside public.</param>
    public static void ImportFiles(List<ImportFileInfo> infos, Action onSuccess, Action onFailure) // UNDO/REDO TODO
    {
        LocalLibrary.StartCoroutine(LocalLibrary.Instance.ImportFiles(infos, onSuccess, onFailure));
    }

    /// <summary>
    /// Update a file
    /// </summary>
    /// <param name="pResourceInformation">Resource to be updated</param>
    /// <param name="pNewResourcePath">Path of the new resource</param>
    /// <param name="pFormat"></param>
    /// <param name="pOnSuccess"></param>
    public static void UpdateResourceFile(ResourceInformation pResourceInformation, string pNewResourcePath, string pFormat, Action pOnSuccess = null)
    {
        LocalLibrary.StartCoroutine(LocalLibrary.Instance.UpdateResourceFile(pResourceInformation, pNewResourcePath, pFormat, pOnSuccess));
    }

    /// <summary>
    /// Verify compatibily for a new resource (only if the old one is in the scene)
    /// </summary>
    /// <param name="pResourceInformation">Resource to be updated</param>
    /// <param name="pNewResourcePath">Path of the new resource</param>
    /// <param name="pFormat"></param>
    /// <param name="pOnSuccess"></param>
    /// <param name="pOnVerificationFailed"></param>
    public static void AreResourceFileCompatible(ResourceInformation pResourceInformation, string pNewResourcePath, string pFormat, Action pOnSuccess = null, Action<string> pOnVerificationFailed = null)
    {
        if (Path.GetExtension(pNewResourcePath) != ".fbx")
            LocalLibrary.Instance.AreResourceFileCompatible(pResourceInformation, pNewResourcePath, pFormat, pOnSuccess, pOnVerificationFailed);
        else
            LocalLibrary.StartCoroutine(LocalLibrary.Instance.AreResourceFileCompatibleFbx(pResourceInformation, pNewResourcePath, pFormat, pOnSuccess, pOnVerificationFailed));
    }

    /// <summary>
    /// Tell the API if the extension given in argument can be a TwinAsset or a Product.
    /// </summary>
    /// <param name="extension">Extension to test.</param>
    /// <returns></returns>
     public static bool IsExtensionLocallyLoadable(string extension)
    {
        return LocalLibrary.Instance.CanLoadExtension(extension);
    }

    /// <summary>
    /// Tell the API if the extension given in argument, which can't be a TwinAsset or a Product, can be a Resource.
    /// </summary>
    /// <param name="extension">Extension to test.</param>
    /// <returns></returns>
    public static bool IsExtensionALocalResource(string extension)
    {
        return !IsExtensionLocallyLoadable(extension);
    }

    /// <summary>
    /// Delete a local resource.
    /// </summary>
    /// <param name="resource">Resource to be deleted.</param>
    public static void Delete(ResourceInformation resource) // UNDO/REDO TODO
    {
        LocalLibrary.Instance.RemoveFile(resource);
    }

    /// <summary>
    /// Rename the resource.
    /// </summary>
    /// <param name="resource">Resource to rename.</param>
    /// <param name="newName">The new name of the resource.</param>
    public static void Rename(ResourceInformation resource, string newName)
    {
        UndoRedoManager.AddUndo(new ResourceRenameUndoRedoAction(resource));

        resource.Rename(newName);
    }

    /// <summary>
    /// Change the type of the resource.
    /// </summary>
    /// <param name="resource">Resource to change the type.</param>
    /// <param name="newType">The new type of the resource.</param>
    public static void ChangeType(ResourceInformation resource, ResourceInformation.RESOURCETYPE newType)
    {
        UndoRedoManager.AddUndo(new ResourceRetypeUndoRedoAction(resource));

        resource.ChangeType(newType);
    }

    #endregion

    #region AbstractAsset Creation

    public static AbstractAsset CreateNewAsset(AbstractAsset parent = null, int id = -1)
    {
        /*
         * TwinPlayer.Instance.IsSceneLoading() will be uncommented when it will be possible to delete Empty Assembly if they don't have have children parts.
         */

        if (TwinPlayer.Instance.IsSceneLoading() && parent != null && (parent is GenericProduct || parent is GenericPart))
        {
            GenericProduct product = (parent is GenericProduct) ? parent as GenericProduct : (parent as GenericPart).Product;
            string name = "Empty" + UnityEngine.Random.Range(0, int.MaxValue);

            while (product.GetChildPartWithName(name) != null)
                name = "Empty" + UnityEngine.Random.Range(0, int.MaxValue);

            var newEmptyPart = GenericPart.Create<GenericPart>(parent.transform, id, name, true);

            newEmptyPart.Product = product;
            newEmptyPart.Label = "Empty Assembly";
            newEmptyPart.isNewPart = true;

            UndoRedoManager.AddUndo(new NewAssetCreateUndoRedoAction(newEmptyPart, parent));

            return newEmptyPart;
        }
        else
        {
            TwinAsset newEmptyAsset = AbstractAsset.Create<TwinAsset>(parent?.transform, id, "Empty Asset", true);
            newEmptyAsset.Label = "Empty Node";

            UndoRedoManager.AddUndo(new NewAssetCreateUndoRedoAction(newEmptyAsset, parent));

            return newEmptyAsset;
        }
    }

    #endregion

    #region AbstractAsset Transform modification

    /// <summary>
    /// Move an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to move.</param>
    /// <param name="moveVector">The movement vector.</param>
    /// <param name="isGlobal">Is the movement in global space or local space.</param>
    public static void Move(AbstractAsset obj, Vector3 moveVector, bool isGlobal, bool addUndoAction)
    {
        if (obj == null)
            return;

        if (addUndoAction)
            UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.Move(moveVector, isGlobal));

        TransactionHelper.Dispatch(transaction);
    }

    private static GameObject moveObject = null;
    /// <summary>
    /// Move a list of AbstractAsset in the global space.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to move.</param>
    /// <param name="moveVector">The movement vector in global space.</param>
    public static void Move(List<AbstractAsset> objs, Vector3 moveVector, bool addUndoAction)
    {
        if (moveObject == null)
            moveObject = new GameObject("Move Object");

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            foreach (AbstractAsset obj in objs)
                obj.transform.localPosition = obj.Position;
            foreach (AbstractAsset obj in objs)
                obj.transform.SetParent(moveObject.transform);

            moveObject.transform.position += moveVector;

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                obj.transform.SetParent((obj.GetParent() != null) ? obj.GetParent().transform : TwinPlayer.Instance.root);
                transaction.AddIfNotNull(obj.SetPosition(obj.transform.localPosition));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the local position of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to set the position of.</param>
    /// <param name="newPosition">New local position.</param>
    public static void SetPosition(AbstractAsset obj, Vector3 newPosition, bool addUndoAction)
    {
        if (obj == null)
            return;

        if (addUndoAction)
            UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetPosition(newPosition));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the local position of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the position of.</param>
    /// <param name="newPosition">New local position.</param>
    public static void SetPosition(List<AbstractAsset> objs, Vector3 newPosition, bool addUndoAction)
    {
        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
                transaction.AddIfNotNull(obj.SetPosition(newPosition));

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the x local position of a list of AbstractAsset
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the x position of.</param>
    /// <param name="newX">New x local position.</param>
    public static void SetPositionX(List<AbstractAsset> objs, float newX, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Position;
                v.x = newX;
                transaction.AddIfNotNull(obj.SetPosition(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the y local position of a list of AbstractAsset
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the y position of.</param>
    /// <param name="newY">New y local position.</param>
    public static void SetPositionY(List<AbstractAsset> objs, float newY, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Position;
                v.y = newY;
                transaction.AddIfNotNull(obj.SetPosition(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the z local position of a list of AbstractAsset
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the z position of.</param>
    /// <param name="newZ">New z local position.</param>
    public static void SetPositionZ(List<AbstractAsset> objs, float newZ, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Position;
                v.z = newZ;
                transaction.AddIfNotNull(obj.SetPosition(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    private static GameObject rotateObject = null;
    /// <summary>
    /// Rotate an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to rotate.</param>
    /// <param name="rotation">Rotation to apply.</param>
    /// <param name="barycentre">Barycenter of the rotation.</param>
    /// <param name="isGlobal">Is the rotation in the global space or local space.</param>
    public static void Rotate(AbstractAsset obj, Vector3 rotation, Vector3 barycentre, bool isGlobal, bool addUndoAction)
    {
        if (obj == null)
            return;

        if (addUndoAction)
            UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        if (isGlobal || barycentre != obj.transform.position)
        {
            if (rotateObject == null)
                rotateObject = new GameObject("Rotate Object");

            rotateObject.transform.rotation = (isGlobal) ? Quaternion.identity : obj.transform.rotation;
            rotateObject.transform.position = barycentre;

            // Rotation

            obj.transform.localPosition = obj.Position;
            obj.transform.localRotation = Quaternion.Euler(obj.Rotation);

            obj.transform.SetParent(rotateObject.transform);

            rotateObject.transform.rotation *= Quaternion.Euler(rotation);

            obj.transform.SetParent((obj.GetParent() != null) ? obj.GetParent().transform : TwinPlayer.Instance.root);
            transaction.AddIfNotNull(obj.SetPosition(obj.transform.localPosition));
            transaction.AddIfNotNull(obj.SetRotation(obj.transform.localRotation.eulerAngles));
        }
        else
        {
            Quaternion res = Quaternion.Euler(obj.Rotation) * Quaternion.Euler(rotation);
            transaction.AddIfNotNull(obj.SetRotation(res.eulerAngles));
        }

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Rotate a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to rotate.</param>
    /// <param name="rotation">Rotation to apply.</param>
    /// <param name="barycentre">Barycenter of the rotation.</param>
    public static void Rotate(List<AbstractAsset> objs, Vector3 rotation, Vector3 barycentre, bool addUndoAction)
    {
        if (rotateObject == null)
            rotateObject = new GameObject("Rotate Object");

        rotateObject.transform.rotation = Quaternion.identity;
        rotateObject.transform.position = barycentre;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            foreach (AbstractAsset obj in objs)
            {
                obj.transform.localPosition = obj.Position;
                obj.transform.localRotation = Quaternion.Euler(obj.Rotation);
            }

            foreach (AbstractAsset obj in objs)
                obj.transform.SetParent(rotateObject.transform);

            rotateObject.transform.rotation *= Quaternion.Euler(rotation);

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                obj.transform.SetParent((obj.GetParent() != null) ? obj.GetParent().transform : TwinPlayer.Instance.root);
                transaction.AddIfNotNull(obj.SetPosition(obj.transform.localPosition));
                transaction.AddIfNotNull(obj.SetRotation(obj.transform.localRotation.eulerAngles));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the local rotation of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to set the local rotation of.</param>
    /// <param name="newRotation">New local rotation.</param>
    public static void SetRotation(AbstractAsset obj, Vector3 newRotation, bool addUndoAction)
    {
        if (obj == null)
            return;

        if (addUndoAction)
            UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetRotation(newRotation));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the local rotation of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the local rotation of.</param>
    /// <param name="newRotation">New local rotation.</param>
    public static void SetRotation(List<AbstractAsset> objs, Vector3 newRotation, bool addUndoAction)
    {
        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
                transaction.AddIfNotNull(obj.SetRotation(newRotation));

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the x local rotation of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the x local rotation of.</param>
    /// <param name="newEulerX">New x local rotation.</param>
    public static void SetRotationEulerX(List<AbstractAsset> objs, float newEulerX, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Rotation;
                v.x = newEulerX;
                transaction.AddIfNotNull(obj.SetRotation(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the y local rotation of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the y local rotation of.</param>
    /// <param name="newEulerY">New y local rotation.</param>
    public static void SetRotationEulerY(List<AbstractAsset> objs, float newEulerY, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Rotation;
                v.y = newEulerY;
                transaction.AddIfNotNull(obj.SetRotation(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the z local rotation of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the z local rotation of.</param>
    /// <param name="newEulerZ">New z local rotation.</param>
    public static void SetRotationEulerZ(List<AbstractAsset> objs, float newEulerZ, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Rotation;
                v.z = newEulerZ;
                transaction.AddIfNotNull(obj.SetRotation(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Scale an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to scale.</param>
    /// <param name="scaleVector">Scale to apply.</param>
    public static void Scale(AbstractAsset obj, Vector3 scaleVector, bool addUndoAction)
    {
        if (obj == null)
            return;

        if (addUndoAction)
            UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetScale(obj.Scale + scaleVector));

        TransactionHelper.Dispatch(transaction);
    }

    private static GameObject scaleObject = null;
    /// <summary>
    /// Scale a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to scale.</param>
    /// <param name="scaleVector">Scale to apply.</param>
    /// <param name="barycentre">Barycenter of the scaling.</param>
    public static void Scale(List<AbstractAsset> objs, Vector3 scaleVector, Vector3 barycentre, bool addUndoAction)
    {
        if (scaleObject == null)
            scaleObject = new GameObject("Scale Object");

        scaleObject.transform.localScale = Vector3.one;
        scaleObject.transform.position = barycentre;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            foreach (AbstractAsset obj in objs)
            {
                obj.transform.localPosition = obj.Position;
                obj.transform.localScale = obj.Scale;
            }

            foreach (AbstractAsset obj in objs)
                obj.transform.SetParent(scaleObject.transform);

            scaleObject.transform.localScale += scaleVector;

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                obj.transform.SetParent((obj.GetParent() != null) ? obj.GetParent().transform : TwinPlayer.Instance.root);
                transaction.AddIfNotNull(obj.SetPosition(obj.transform.localPosition));
                transaction.AddIfNotNull(obj.SetScale(obj.transform.localScale));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the local scale of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset set the scale of.</param>
    /// <param name="newScale">New local scale.</param>
    public static void SetScale(AbstractAsset obj, Vector3 newScale, bool addUndoAction)
    {
        if (obj == null)
            return;

        if (addUndoAction)
            UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetScale(newScale));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the local scale of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset set the scale of.</param>
    /// <param name="newScale">New local scale.</param>
    public static void SetScale(List<AbstractAsset> objs, Vector3 newScale, bool addUndoAction)
    {
        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
                transaction.AddIfNotNull(obj.SetScale(newScale));

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the x local scale of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset set the x scale of.</param>
    /// <param name="newX">New x local scale.</param>
    public static void SetScaleX(List<AbstractAsset> objs, float newX, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Scale;
                v.x = newX;
                transaction.AddIfNotNull(obj.SetScale(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the y local scale of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset set the y scale of.</param>
    /// <param name="newY">New y local scale.</param>
    public static void SetScaleY(List<AbstractAsset> objs, float newY, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Scale;
                v.y = newY;
                transaction.AddIfNotNull(obj.SetScale(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the z local scale of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset set the z scale of.</param>
    /// <param name="newZ">New z local scale.</param>
    public static void SetScaleZ(List<AbstractAsset> objs, float newZ, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetTransformModificationUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.Scale;
                v.z = newZ;
                transaction.AddIfNotNull(obj.SetScale(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    #endregion

    #region AbstractAsset Hierarchy modification
    public static bool AreHierarchiesEqual(GameObject go1, GameObject go2, bool checkNames = true)
    {
        // Early exit if child counts differ
        if (go1 == null || go2 == null)
            return false;

        if (go1.transform.childCount != go2.transform.childCount)
            return false;

        for (int i = 0; i < go1.transform.childCount; i++)
        {
            GameObject child1 = go1.transform.GetChild(i).gameObject;
            GameObject child2 = go2.transform.GetChild(i).gameObject;

            // Optionally check names
            if (checkNames && child1.name != child2.name)
                return false;

            // Recursively compare children, passing on the checkNames flag
            if (!AreHierarchiesEqual(child1, child2, checkNames))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Show an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to make visible.</param>
    public static void Show(AbstractAsset obj)
    {
        UndoRedoManager.AddUndo(new AssetShowUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.Show());

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Hide an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to make invisible.</param>
    public static void Hide(AbstractAsset obj)
    {
        UndoRedoManager.AddUndo(new AssetHideUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.Hide());

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Delete an TwinAsset from the scene.
    /// </summary>
    /// <param name="asset">TwinAsset to delete.</param>
    public static void Delete(TwinAsset asset, bool addUndoAction)
    {
        if (addUndoAction)
            UndoRedoManager.AddUndo(new AssetDeleteUndoRedoAction(asset));

        asset.GetDeleted();
    }

    /// <summary>
    /// Test to know if an AbstractAsset can be moved under the AbstractAsset precised as a parent.
    /// </summary>
    /// <param name="moved">AbstractAsset moved.</param>
    /// <param name="newParent">New parent.</param>
    /// <returns>Move is legal or not.</returns>
    private static bool TestMoveOK(AbstractAsset moved, AbstractAsset newParent)
    {
        // Testing if the moved and newParent are the same
        if (moved == newParent)
            return false;

        // Testing that the new parent is not under the moved object.
        if (newParent != null)
        {
            Listable obj = newParent.GetParent();

            int i = 0;
            while (obj != null)
            {
                i++;
                if (obj == moved)
                {
                    DigitalTwinMaker.Console.Log("You can't move an object under one of its children.", LOG_SEVERITY.Low);

                    return false;
                }
                else if (obj == obj.GetParent())
                {
                    DigitalTwinMaker.Console.Log("An object has itself as its parent. Shouldn't happen, contact an administrator.", LOG_SEVERITY.High);

                    return false;
                }
                else if (i > 1000)
                {
                    DigitalTwinMaker.Console.Log("Probably an infinite recursion. Shouldn't happen, contact an amdinistrator.", LOG_SEVERITY.High);

                    return false;
                }

                obj = obj.GetParent();
            }
        }

        // Testing owner product for part
        if (moved is GenericPart part)
        {
            if (!((newParent is GenericProduct && newParent == part.Product) || (newParent is GenericPart && (newParent as GenericPart).Product == part.Product)))
            {
                DigitalTwinMaker.Console.Log("Moving a subobject outside of its hierarchical object is not authorized.", LOG_SEVERITY.Low, true);

                return false;
            }
            else if (newParent == null)
            {
                DigitalTwinMaker.Console.Log("Moving a subobject outside of its hierarchical object is not authorized.", LOG_SEVERITY.Low, true);

                return false;
            }
            else if (newParent is GenericProduct && newParent.model == null && newParent.subModel == null) // Since GenericProduct might just be an empty node containing the model
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Move an AbstractAsset under another AbtrastAsset.
    /// </summary>
    /// <param name="moved">Moved AbstractAsset</param>
    /// <param name="newParent">New parent.</param>
    /// <param name="testMoveOK">Need to do the move test or not.</param>
    /// <param name="position">Position as child in the new parent.</param>
    private static void MoveSingle(AbstractAsset moved, AbstractAsset newParent, bool testMoveOK = true, int position = 0)
    {
        if (newParent == null)
            newParent = TwinPlayer.Instance.root.GetComponent<SceneNode>();

        if (testMoveOK && !TestMoveOK(moved, newParent))
        {
            return;
        }

        newParent.Add(moved, position);
    }

    private static AssetMoveUndoRedoAction assetMoveUndoRedoAction = null;
    /// <summary>
    /// Move an AbstractAsset under another AbstractAsset
    /// </summary>
    /// <param name="moved">AbstractAsset moved.</param>
    /// <param name="newParent">New parent.</param>
    /// <param name="position">Position as child in the new parent.</param>
    public static void Move(AbstractAsset moved, AbstractAsset newParent, bool addUndoAction, bool newUndoAction, int position = 0)
    {
        if (moved == null || !TestMoveOK(moved, newParent))
            return;

        if (newParent == null)
            newParent = TwinPlayer.Instance.root.GetComponent<SceneNode>();

        if (addUndoAction)
        {
            if (newUndoAction)
                assetMoveUndoRedoAction = new AssetMoveUndoRedoAction(newParent);

            assetMoveUndoRedoAction.AddMoveToUndo(moved, position);

            if (newUndoAction)
                UndoRedoManager.AddUndo(assetMoveUndoRedoAction);
        }

        MoveSingle(moved, newParent, false, position);
    }

    /*/// <summary>
    /// Move a list of AbstractAsset under another AbstractAsset
    /// </summary>
    /// <param name="moved">Lsit of AbstractAsset moved.</param>
    /// <param name="newParent">New parent.</param>
    /// <param name="position">Position as child in the new parent.</param>
    public static void Move(List<AbstractAsset> movedObjs, AbstractAsset newParent, bool addUndoAction, int position = 0)
    {
        if (newParent == null)
            newParent = TwinPlayer.Instance.root.GetComponent<SceneNode>();

        foreach (AbstractAsset moved in movedObjs)
        {
            if (!TestMoveOK(moved, newParent))
            {
                return;
            }
        }

        if (newParent == null)
            newParent = TwinPlayer.Instance.root.GetComponent<SceneNode>();

        AssetMoveUndoRedoAction undo = new AssetMoveUndoRedoAction(newParent, position);

        foreach (AbstractAsset moved in movedObjs)
        {
            if (addUndoAction)
                undo.AddMoveToUndo(moved);

            MoveSingle(moved, newParent, false, position);

            position++;
        }

        if (addUndoAction)
            UndoRedoManager.AddUndo(undo);
    }*/

    #endregion

    #region AbstractAsset Property modification

    /// <summary>
    /// Rename the label of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to rename.</param>
    /// <param name="label">New label.</param>
    public static void Rename(AbstractAsset obj, string label)
    {
        if (label.CompareTo(obj.Label) == 0)
            return;

        UndoRedoManager.AddUndo(new AssetRenameUndoRedoAction(obj));

        obj.Label = label;
    }

    /// <summary>
    /// Set the IsAlwaysVisible parameter of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to modify.</param>
    /// <param name="value">New value of IsAlwaysVisible</param>
    public static void SetIsAlwaysVisible(AbstractAsset obj, bool value)
    {
        if (value == obj.IsAlwaysVisible)
            return;

        UndoRedoManager.AddUndo(new AssetAlwaysVisibleUndoRedoAction(obj, value));

        obj.IsAlwaysVisible = value;
    }

    /// <summary>
    /// Set the IsAlwaysVisible parameter of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to modify.</param>
    /// <param name="value">New value of IsAlwaysVisible</param>
    public static void SetIsAlwaysVisible(List<AbstractAsset> objs, bool value)
    {
        if (objs == null || objs.Count == 0)
            return;

        UndoRedoManager.AddUndo(new AssetAlwaysVisibleUndoRedoAction(objs, value));

        OnMultiEditionStart();

        foreach (AbstractAsset obj in objs)
            obj.IsAlwaysVisible = value;

        OnMultiEditionEnd();
    }

    /// <summary>
    /// Set the ImmersiveOnly parameter of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to modify.</param>
    /// <param name="value">New value of ImmersiveOnly</param>
    public static void SetImmersiveOnly(AbstractAsset obj, bool value)
    {
        if (value == obj.ImmersiveOnly)
            return;

        UndoRedoManager.AddUndo(new AssetImmersiveOnlyUndoRedoAction(obj, value));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetImmersiveOnly(value));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the ImmersiveOnly parameter of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to modify.</param>
    /// <param name="value">New value of ImmersiveOnly</param>
    public static void SetImmersiveOnly(List<AbstractAsset> objs, bool value)
    {
        if (objs == null || objs.Count == 0)
            return;

        UndoRedoManager.AddUndo(new AssetImmersiveOnlyUndoRedoAction(objs, value));

        OnMultiEditionStart();

        Transaction transaction = TransactionHelper.Create(true);

        foreach (AbstractAsset obj in objs)
            transaction.AddIfNotNull(obj.SetImmersiveOnly(value));

        TransactionHelper.Dispatch(transaction);

        OnMultiEditionEnd();
    }

    /// <summary>
    /// Set the Traversable parameter of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to modify.</param>
    /// <param name="value">New value of Traversable</param>
    public static void SetTraversable(AbstractAsset obj, bool value)
    {
        if (value == obj.Traversable)
            return;

        UndoRedoManager.AddUndo(new AssetTraversableUndoRedoAction(obj, value));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetTraversable(value));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the Traversable parameter of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to modify.</param>
    /// <param name="value">New value of Traversable</param>
    public static void SetTraversable(List<AbstractAsset> objs, bool value)
    {
        if (objs == null || objs.Count == 0)
            return;

        UndoRedoManager.AddUndo(new AssetTraversableUndoRedoAction(objs, value));

        OnMultiEditionStart();

        Transaction transaction = TransactionHelper.Create(true);

        foreach (AbstractAsset obj in objs)
            transaction.AddIfNotNull(obj.SetTraversable(value));

        TransactionHelper.Dispatch(transaction);

        OnMultiEditionEnd();
    }

    /// <summary>
    /// Set the Blocking Interaction parameter of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to modify.</param>
    /// <param name="value">New value of Blocking interaction</param>
    public static void SetBlockingInteraction(AbstractAsset obj, bool value)
    {
        if (value == obj.BlockingInteraction)
            return;

        UndoRedoManager.AddUndo(new AssetBlockingInteractionUndoRedoAction(obj, value));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetBlockingInteraction(value));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the Blocking Interaction parameter of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to modify.</param>
    /// <param name="value">New value of Blocking Interaction</param>
    public static void SetBlockingInteraction(List<AbstractAsset> objs, bool value)
    {
        if (objs == null || objs.Count == 0)
            return;

        UndoRedoManager.AddUndo(new AssetBlockingInteractionUndoRedoAction(objs, value));

        OnMultiEditionStart();

        Transaction transaction = TransactionHelper.Create(true);

        foreach (AbstractAsset obj in objs)
            transaction.AddIfNotNull(obj.SetBlockingInteraction(value));

        TransactionHelper.Dispatch(transaction);

        OnMultiEditionEnd();
    }

    /// <summary>
    /// Set the PartOfNavMesh parameter of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to modify.</param>
    /// <param name="value">New value of PartOfNavMesh</param>
    public static void SetPartOfNavMesh(AbstractAsset obj, bool value)
    {
        if (value == obj.PartOfNavMesh)
            return;

        UndoRedoManager.AddUndo(new AssetPartOfNavMeshUndoRedoAction(obj, value));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetPartOfNavMesh(value));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the PartOfNavMesh parameter of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to modify.</param>
    /// <param name="value">New value of PartOfNavMesh</param>
    public static void SetPartOfNavMesh(List<AbstractAsset> objs, bool value)
    {
        if (objs == null || objs.Count == 0)
            return;

        UndoRedoManager.AddUndo(new AssetPartOfNavMeshUndoRedoAction(objs, value));

        OnMultiEditionStart();

        Transaction transaction = TransactionHelper.Create(true);

        foreach (AbstractAsset obj in objs)
            transaction.AddIfNotNull(obj.SetPartOfNavMesh(value));

        TransactionHelper.Dispatch(transaction);

        OnMultiEditionEnd();
    }

    /// <summary>
    /// Set the indicator display parameter of an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to modify.</param>
    /// <param name="value">New value of indicator display</param>
    public static void SetIndicatorDisplay(AbstractAsset obj, bool value)
    {
        if (value == obj.IndicatorDisplay)
            return;

        UndoRedoManager.AddUndo(new AssetIndicatorDisplayUndoRedoAction(obj, value));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetIndicatorDisplay(value));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the Traversable parameter of a list of AbstractAsset.
    /// </summary>
    /// <param name="objs">List of AbstractAsset to modify.</param>
    /// <param name="value">New value of Traversable</param>
    public static void SetIndicatorDisplay(List<AbstractAsset> objs, bool value)
    {
        if (objs == null || objs.Count == 0)
            return;

        UndoRedoManager.AddUndo(new AssetIndicatorDisplayUndoRedoAction(objs, value));

        OnMultiEditionStart();

        Transaction transaction = TransactionHelper.Create(true);

        foreach (AbstractAsset obj in objs)
            transaction.AddIfNotNull(obj.SetIndicatorDisplay(value));

        TransactionHelper.Dispatch(transaction);

        OnMultiEditionEnd();
    }

    public static void SetIndicatorDelta(AbstractAsset obj, Vector3 delta, bool addUndoAction)
    {
        if (obj == null)
            return;

        if (addUndoAction)
            UndoRedoManager.AddUndo(new AssetIndicatorDeltaUndoRedoAction(obj));

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(obj.SetIndicatorDelta(delta));

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set the x local position of a list of AbstractAsset
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the x position of.</param>
    /// <param name="newX">New x local position.</param>
    public static void SetIndicatorDeltaX(List<AbstractAsset> objs, float newX, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetIndicatorDeltaUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.IndicatorDelta;
                v.x = newX;
                transaction.AddIfNotNull(obj.SetIndicatorDelta(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the y local position of a list of AbstractAsset
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the y position of.</param>
    /// <param name="newY">New y local position.</param>
    public static void SetIndicatorDeltaY(List<AbstractAsset> objs, float newY, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetIndicatorDeltaUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.IndicatorDelta;
                v.y = newY;
                transaction.AddIfNotNull(obj.SetIndicatorDelta(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    /// <summary>
    /// Set the z local position of a list of AbstractAsset
    /// </summary>
    /// <param name="objs">List of AbstractAsset to set the z position of.</param>
    /// <param name="newZ">New z local position.</param>
    public static void SetIndicatorDeltaZ(List<AbstractAsset> objs, float newZ, bool addUndoAction)
    {
        Vector3 v;

        if (objs != null)
        {
            if (addUndoAction)
                UndoRedoManager.AddUndo(new AssetIndicatorDeltaUndoRedoAction(objs));

            OnMultiEditionStart();

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractAsset obj in objs)
            {
                v = obj.IndicatorDelta;
                v.z = newZ;
                transaction.AddIfNotNull(obj.SetIndicatorDelta(v));
            }

            TransactionHelper.Dispatch(transaction);

            OnMultiEditionEnd();
        }
    }

    #endregion

    #region  AbstractAsset IOT modification

    /// <summary>
    /// Associate a datasource to an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to associate to.</param>
    /// <param name="dataSource">DataSource to be associated.</param>
    public static void AddDataSource(AbstractAsset obj, DataSource dataSource)
    {
        if (obj.AddDataSource(dataSource))
            UndoRedoManager.AddUndo(new DataSourceAddUndoRedoAction(obj, dataSource));
    }

    /// <summary>
    /// Remove a datasource from an AbstractAsset.
    /// </summary>
    /// <param name="obj">AbstractAsset to remove from.</param>
    /// <param name="dataSource">DataSource to be removed.</param>
    public static void RemoveDataSource(AbstractAsset obj, DataSource dataSource)
    {
        var undo = new DataSourceRemoveUndoRedoAction(obj, dataSource);
        if (obj.RemoveDataSource(dataSource, out bool parentHasSameDataSource))
        {
            if (parentHasSameDataSource)
                undo.ParentHadSameDataSource();

            UndoRedoManager.AddUndo(undo);
        }
    }

    #endregion

    #region Console Logging

    /// <summary>
    /// Log to the console.
    /// </summary>
    /// <param name="log">Log.</param>
    /// <param name="popUp">Need to make a pop-up appear.</param>
    public static void Log(DTMLog log, bool popUp = false)
    {
        DigitalTwinMaker.Console.Log(log, popUp);
    }

    /// <summary>
    /// Log to the console.
    /// </summary>
    /// <param name="message">Message log.</param>
    /// <param name="severity">Severity of the log.</param>
    /// <param name="popUp">Need to make a pop-up appear.</param>
    public static void Log(string message, LOG_SEVERITY severity, bool popUp = false)
    {
        DigitalTwinMaker.Console.Log(message, severity, popUp);
    }

    /// <summary>
    /// Log an error to the console.
    /// </summary>
    /// <param name="message">Message log.</param>
    /// <param name="severity">Severity of the log.</param>
    /// <param name="stackTrace">Stacktrace of the error.</param>
    /// <param name="popUp">Need to make a pop-up appear.</param>
    public static void LogError(string message, LOG_SEVERITY severity, System.Diagnostics.StackTrace stackTrace, bool popUp = false)
    {
        DigitalTwinMaker.Console.LogError(message, severity, stackTrace, popUp);
    }

    #endregion

    #region UMI3D

    /// <summary>
    /// Get the UMI3D Settings
    /// </summary>
    /// <param name="signaling">Signaling receiving the value.</param>
    /// <param name="room">Room receiving the value.</param>
    /// <param name="name">Name receiving the value.</param>
    /// <param name="port">Port receiving the value.</param>
    /// <param name="domain">Domain receiving the value.</param>
    public static void GetUMI3DServerSettings(out IUMI3DManagementService.UMI3DServerSettings settings)
    {
        TwinPlayer.Instance.GetUMI3DSettings(out settings, false);
    }

    /// <summary>
    /// Set the UMI3D Settings.
    /// </summary>
    /// <param name="signaling">New Signaling.</param>
    /// <param name="room">New Room.</param>
    /// <param name="name">New Name.</param>
    /// <param name="port">New Port.</param>
    /// <param name="domain">New Domain.</param>
    public static void SetUMI3DServerSettings(IUMI3DManagementService.UMI3DServerSettings settings)
    {
        UndoRedoManager.AddUndo(new UMI3DSettingsSetUndoRedoAction());

        TwinPlayer.Instance.SetUMI3DSettings(settings);
    }

    /// <summary>
    /// Set the default UMI3D Settings (when creating a new save).
    /// </summary>
    public static void SetDefaultUMI3DServerSettings(IUMI3DManagementService.UMI3DServerSettings settings)
    {
        TwinPlayer.Instance.SetDefaultUMI3DSettings(settings);
    }

    /// <summary>
    /// Launch UMI3D.
    /// </summary>
    public static void LaunchUMI3D()
    {
        TwinPlayer.Instance.LaunchUMI3D();
    }

    /// <summary>
    /// Stop UMI3D.
    /// </summary>
    public static void StopUMI3D()
    {
        TwinPlayer.Instance.StopUMI3D();
    }

    #endregion

    #region File

    /// <summary>
    /// Save the project.
    /// </summary>
    /// <param name="UISave">Save of the UI.</param>
    public static void Save(JsonEntity UISave, Action<string> onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.Save(UISave, onSuccess, onFailure);
    }

    /// <summary>
    /// Save the project with a new file name.
    /// </summary>
    /// <param name="fileName">File name to save as.</param>
    /// <param name="UISave">Save of the UI.</param>
    public static void SaveAs(string fileName, JsonEntity UISave, Action<string> onSuccess, Action<string> onFailure)
    {
        TwinPlayer.Instance.SaveAs(fileName, UISave, onSuccess, onFailure);
    }

    /// <summary>
    /// Load a project.
    /// </summary>
    /// <param name="fileName">File of the project to load.</param>
    public static void Load(string fileName)
    {
        TwinPlayer.Instance.Load(fileName);
    }

    /// <summary>
    /// Launch a new project.
    /// </summary>
    /// <param name="templateId">Id of the possible template.</param>
    public static void New(ProjectType type)
    {
        Dreamtime.Modding.Import.AddonImporter.ResetImporter();
        TwinPlayer.Instance.Load(null, type);
    }

    /// <summary>
    /// Get the extension of the type of project.
    /// </summary>
    /// <param name="type"></param>
    public static string GetExtension(ProjectType type)
    {
        if (TwinPlayer.fileExtension.TryGetValue(type, out string extension))
            return extension;

        return TwinPlayer.fileExtension[ProjectType.VR];
    }

    /// <summary>
    /// Close the current project.
    /// </summary>
    public static void CloseProject()
    {
        Dreamtime.Modding.Import.AddonImporter.ResetImporter();
        TwinPlayer.Instance.Close();
    }

    /// <summary>
    /// Close Dreamtime.
    /// </summary>
    public static void CloseDreamtime()
    {
        TwinPlayer.Instance.CloseDreamtime();
    }

    /// <summary>
    /// Restore the unsaved local file
    /// </summary>
    public static void RestoreUnsavedLocalFile()
    {
        TwinPlayer.Instance.RestoreUnsavedLocalFile();
    }

    /// <summary>
    /// Delete the unsaved local file
    /// </summary>
    public static void DeleteUnsavedLocalFile()
    {
        TwinPlayer.Instance.DeleteUnsavedLocalFile();
    }

    /// <summary>
    /// Check again if there are any unsaved local file for restoration.
    /// </summary>
    public static void RetryCheckUnsavedLocalFile()
    {
        TwinPlayer.StartCoroutine(TwinPlayer.Instance.CheckForUnsavedLocalDiffs());
    }

    /// <summary>
    /// Delete the local diff save of the scenario/project given.
    /// </summary>
    /// <param name="scenario"></param>
    /// <param name="project"></param>
    public static void DeleteLocalSave(Scenario scenario, Project project)
    {
        TwinPlayer.Instance.DeleteAllDiffs(project, scenario);
    }

    /// <summary>
    /// Check if some changes have not been saved.
    /// </summary>
    /// <returns>True if there are changes that need to be saved.</returns>
    public static bool HasUnsavedChanges()
    {
        return TwinPlayer.Instance.HasUnsavedChanges();
    }

    /// <summary>
    /// Gets the current state of the project.
    /// </summary>
    /// <param name="loadingSave"></param>
    /// <param name="uiSave"></param>
    /// <param name="onSuccess"></param>
    /// <param name="onError"></param>
    public static void GetCurrentDTMSaveFile(string loadingSave, JsonEntity uiSave, Action<byte[]> onSuccess, Action<string> onError)
    {
        TwinPlayer.Instance.GetCurrentDTMSaveFile(loadingSave, uiSave, onSuccess, onError);
    }

    public static void GetCurrentDTMSaveFile(string loadingSave, JsonEntity uiSave, Action<FileListToUpload> onSuccess, Action<string> onError)
    {
        TwinPlayer.Instance.GetCurrentDTMSaveFile(loadingSave, uiSave, onSuccess, onError);
    }

    #endregion

    #region Components

    public class ComponentInformation : JsonEntity
    {
        public string type = "";
        public string label = "";
        public string inspectorFullName = "";
        public string gizmoFullName = "";
        public bool isMaterial = false;
        public bool hideAddToAsset = false;
        public bool hideInAsset = false;
        public string pathInExporer = "";
    }

    public static Dictionary<string, string> componentInspectorMap = new();

    /// <summary>
    /// Get all components that can be added to the scene.
    /// </summary>
    /// <returns>List of component that can be created.</returns>
    public static List<ComponentInformation> GetComponents()
    {
        var components = new List<ComponentInformation>();

        List<Type> lst = TwinPlayer.GetEnumerableOfType<AbstractComponent>();

        foreach (Type type in lst)
        {
            var componentInformation = new ComponentInformation
            {
                type = type.ToString(),
                isMaterial = false//typeof(MaterialComponent).IsAssignableFrom(type)
            };

            if (typeof(AbstractGenericComponent).IsAssignableFrom(type))
                componentInformation.inspectorFullName = "GenericComponent";
            else
                componentInformation.inspectorFullName = componentInspectorMap.ContainsKey(componentInformation.type) ? componentInspectorMap[componentInformation.type] : null;

            // Researching attributes in the component
            foreach (object attribute in type.GetCustomAttributes(false))
            {
                switch (attribute)
                {
                    case ComponentLabel labelAttr:
                        componentInformation.label = labelAttr.Label;
                        break;
                    case HiddenComponent hiddenAttr:
                        componentInformation.hideAddToAsset = hiddenAttr.HideAddToAsset;
                        componentInformation.hideInAsset = hiddenAttr.HideInAsset;
                        break;
                    case AssetPathAttribute pathAttr:
                        componentInformation.pathInExporer = pathAttr.Path;
                        break;
                    case ComponentGizmoAttribute gizmoAttr:
                        componentInformation.gizmoFullName = gizmoAttr.FullGizmoClassName;
                        break;
                    default:
                        break;
                }
            }

            if (componentInformation.label == "")
            {
                componentInformation.label = TwinPlayer.AddSpacesToSentence(type.ToString(), true);
            }

            components.Add(componentInformation);
        }

        return components;
    }

    private static List<(AbstractComponent component, string componentName, Type type, string assetName)> tmpGetComponentInstances = new();

    /// <summary>
    /// Return all component instantiated.
    /// </summary>
    /// <returns>(componentId, component name; componentType, asset label which has the component)</returns>
    public static IReadOnlyList<(AbstractComponent component, string componentName, Type type, string assetName)> GetComponentInstances()
    {
        tmpGetComponentInstances.Clear();

        foreach (AbstractComponent component in TwinPlayer.Instance.GetAllComponents().OrderBy(c => c.GetType().Name))
        {
            Type type = component.GetType();
            string componentName = type.Name;

            foreach (object attribute in type.GetCustomAttributes(false))
            {
                if (attribute is ComponentLabel label)
                    componentName = label.Label;
            }

            tmpGetComponentInstances.Add((component, componentName, type, (component.GetCollection() as AbstractAsset)?.Label));
        }

        return tmpGetComponentInstances;
    }

    /// <summary>
    /// Add a Component to an AbstractAsset.
    /// </summary>
    /// <param name="componentInfo">The name of the component to add.</param>
    /// <param name="obj">The object on which the component will be added.</param>
    public static AbstractComponent AddComponent(AssetComponentInformation componentInfo, AbstractAsset obj, int id = -1)
    {
        if (obj == null || componentInfo == null)
            return null;

        AbstractComponent component = TwinPlayer.Instance.GetDTMComponent(componentInfo.baseId);

        if (component == null)
            DigitalTwinMaker.Console.Log("The component named <b>" + componentInfo.baseId + "</b> was not found. It might have been removed from DTM.", LOG_SEVERITY.Medium);
        else
        {
            component.id = id;
            component.Information = componentInfo;
            component.Connector = componentInfo.connector;

            if (obj.AddComponent(component))
            {
                UndoRedoManager.AddUndo(new ComponentAddUndoRedoAction(obj, component, componentInfo));

                return component;
            }
        }

        return null;
    }

    /// <summary>
    /// Add a component to a list of AbstractAsset.
    /// </summary>
    /// <param name="componentInfo">The name of the component to add.</param>
    /// <param name="objs">The object on which the component will be added.</param>
    public static void AddComponent(AssetComponentInformation componentInfo, List<AbstractAsset> objs, List<int> ids = null)
    {
        if (objs == null || objs.Count == 0)
            return;
        else if (objs.Count == 1)
        {
            AddComponent(componentInfo, objs[0], (ids != null && ids.Count > 0) ? ids[0] : -1);

            return;
        }

        AbstractComponent component = TwinPlayer.Instance.GetDTMComponent(componentInfo.baseId);
        Type componentType = component.GetType();

        if (component == null)
            DigitalTwinMaker.Console.Log("The component named <b>" + componentInfo + "</b> was not found. It might have been removed from DTM.", LOG_SEVERITY.Medium);
        else if (!component.IsMultiEditable())
            DigitalTwinMaker.Console.Log("The component <b>" + componentInfo + "</b> is not multiEditable. You can't add it to a multi-selection.", LOG_SEVERITY.Medium);
        else
        {
            // Look if some assets already have the component.
            int min = int.MaxValue;
            var treatedObjs = new Dictionary<AbstractAsset, int>();

            int n;
            foreach (AbstractAsset obj in objs)
            {
                n = obj.Components.Where(c => c.GetType() == componentType).Count();

                if (n < min)
                    min = n;

                treatedObjs.Add(obj, n);
            }

            // Add the component to the ones that doesn't have it, or to everyone if they all have them.
            var undoRedoAction = new ComponentAddUndoRedoAction(componentInfo);

            AbstractComponent comp;

            OnMultiEditionStart();

            for (int i = 0; i < objs.Count; i++)
            {
                if (treatedObjs[objs[i]] != min)
                    continue;

                comp = component.Clone();
                comp.id = (ids != null && ids.Count > i) ? ids[i] : -1;
                comp.Information = componentInfo;
                comp.Connector = componentInfo.connector;

                if (objs[i]?.AddComponent(comp) ?? false)
                    undoRedoAction.Add(objs[i], comp);
            }

            OnMultiEditionEnd();

            if (undoRedoAction.HasSomethingToUndoRedo())
                UndoRedoManager.AddUndo(undoRedoAction);
        }
    }

    /// <summary>
    /// Send a message to a Component.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <param name="component">The component concerned by the message.</param>
    public static void SendMessageToComponent(AbstractComponentMessage message, AbstractComponent component, bool addUndoAction)
    {
        if (message == null || component == null)
            return;

        if (addUndoAction)
            UndoRedoManager.AddUndo(new ComponentMessageUndoRedoAction(component));

        component.ReceiveMessage(message);
    }

    /// <summary>
    /// Send a message to multiple components.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <param name="components">The components concerned by the message.</param>
    public static void SendMessageToComponents(AbstractComponentMessage message, List<AbstractComponent> components, bool addUndoAction)
    {
        if (message == null)
            return;

        ComponentMessageUndoRedoAction undoRedoAction = null;

        if (addUndoAction)
            undoRedoAction = new ComponentMessageUndoRedoAction();

        OnMultiEditionStart();

        foreach (AbstractComponent component in components)
            if (component != null)
            {
                if (addUndoAction)
                    undoRedoAction.Add(component);

                component.ReceiveMessage(message);
            }

        OnMultiEditionEnd();

        if (addUndoAction && undoRedoAction.HasSomethingToUndoRedo())
            UndoRedoManager.AddUndo(undoRedoAction);
    }

    /// <summary>
    /// Get the information for the inspector of the component.
    /// </summary>
    /// <param name="component">Component from which you need informations.</param>
    /// <returns>The information message from the component.</returns>
    public static AbstractComponentMessage GetComponentInformation(AbstractComponent component)
    {
        return component?.GetInformation();
    }

    /// <summary>
    /// Remove a Component from an AbstractAsset.
    /// </summary>
    /// <param name="component">The component to remove.</param>
    /// <param name="obj">The object from which it is removed.</param>
    public static void RemoveComponent(AbstractComponent component, AbstractAsset obj)
    {
        if (component == null || obj == null)
            return;

        if (obj.RemoveComponent(component))
            UndoRedoManager.AddUndo(new ComponentRemoveUndoRedoAction(obj, component));
        else
        {
            DigitalTwinMaker.Console.Log("The component <b>" + component.GetType() + "</b> could not be removed from the abstractAsset.", LOG_SEVERITY.Medium);
        }
    }

    #endregion

    #region Material

    public class MaterialAssetInformation : JsonEntity
    {
        public string id = "";
        public string label = "";
        public string classInspectorFullName = "";
        public bool hideInAsset = false;
        public string pathInExporer = "";
    }

    private static readonly Dictionary<Type, MaterialAssetInspector> materialAssetInspectorMap = new();

    public static List<MaterialAssetInformation> GetMaterialAssets()
    {
        var materialAssetsList = new List<MaterialAssetInformation>();

        materialAssetInspectorMap.Clear();
        foreach (Type inspector in TwinPlayer.GetEnumerableOfType<MaterialAssetInspector>())
            foreach (object attribute in inspector.GetCustomAttributes(false))
                if (attribute is MaterialAssetInspectorAttribute MaterialInspectorAttribute)
                    materialAssetInspectorMap[MaterialInspectorAttribute.type] = (MaterialAssetInspector)Activator.CreateInstance(inspector);

        foreach (MaterialAsset materialAsset in MaterialAssetManager.Instance.GetMaterialAssets())
        {
            materialAssetsList.Add(GetMaterialAsset(materialAsset));
        }

        return materialAssetsList;
    }

    public static MaterialAssetInformation GetMaterialAsset(MaterialAsset materialAsset)
    {
        var materialAssetInformation = new MaterialAssetInformation
        {
            id = materialAsset.id,
            pathInExporer = materialAsset.pathInExplorer
        };
        materialAssetInformation.label = materialAsset?.Information?.name;
        bool labelWasSet = materialAssetInformation.label != null;

        string className = materialAsset.GetType().FullName;
        materialAssetInformation.classInspectorFullName = componentInspectorMap.ContainsKey(className) ? componentInspectorMap[className] : null;

        Type type = materialAsset.GetType();
        foreach (object attribute in type.GetCustomAttributes(false))
        {
            if (attribute is MaterialLabel materialLabel && !labelWasSet)
                materialAssetInformation.label = materialLabel.Label;
            else if (attribute is HiddenMaterial hiddenMaterial)
            {
                materialAssetInformation.hideInAsset = hiddenMaterial.HideInAsset;
            }
        }

        if (materialAssetInformation.label == "")
        {
            materialAssetInformation.label = TwinPlayer.AddSpacesToSentence(type.ToString(), true);
        }

        if (!labelWasSet)
            materialAsset.Information.name = materialAssetInformation.label;

        return materialAssetInformation;
    }

    public static List<(string, Action<string>)> GetMaterialType()
    {
        List<(Type type, string label, AssetMaterialAssetInformation info)> l = GetMaterialAssetType();
        return l.Select(c => CreateMaterialAsset(c.type, c.label, c.info)).ToList();
    }

    private static (string, Action<string>) CreateMaterialAsset(Type type, string label, AssetMaterialAssetInformation info)
    {
        return (label, (s) =>
        {
            MaterialAsset mat = DigitalTwinMaker.MaterialAsset.MaterialAssetCreator.CreateMaterialAsset(type, s, info);
        }
        );
    }

    public static void DuplicateMaterialAsset(MaterialAssetInformation information, string name)
    {
        MaterialAsset asset = MaterialAssetManager.Instance.GetMaterialAsset(information.id);
        MaterialAssetCreator.DuplicateMaterialAsset(asset, name);
    }

    public static void DeleteMaterialAsset(MaterialAssetInformation information)
    {
        MaterialAsset asset = MaterialAssetManager.Instance.GetMaterialAsset(information.id);
        MaterialAssetManager.Instance.DeleteMaterialAsset(asset);
    }

    public static (MaterialAsset, MaterialAssetInspector) GetMaterialInspector(MaterialAssetInformation information)
    {
        MaterialAsset asset = MaterialAssetManager.Instance.GetMaterialAsset(information.id);
        Type t = asset.GetType();
        return (asset, materialAssetInspectorMap.ContainsKey(t) ? materialAssetInspectorMap[t] : null);
    }

    /// <summary>
    /// Get all the connectors that can be created.
    /// </summary>
    /// <returns>List of (type, label) of the connectors that can be created.</returns>
    public static List<(Type type, string label, AssetMaterialAssetInformation info)> GetMaterialAssetType()
    {
        List<Type> lst = TwinPlayer.GetEnumerableOfMaterialAssetType();
        var ret = new List<(Type type, string label, AssetMaterialAssetInformation info)>();
        foreach (Type t in lst)
        {
            string label = null;
            string modId = null;
            foreach (object attribute in t.GetCustomAttributes(false))
            {
                if (attribute is DigitalTwinMaker.MaterialAsset.MaterialLabel l)
                {
                    label = l.Label;
                }
                else if (attribute is DigitalTwinMaker.MaterialAsset.MaterialModId Mod)
                {
                    modId = Mod.Id;
                }
            }

            var info = new AssetMaterialAssetInformation(null, null, modId, label, null);

            ret.Add((t, label ?? t.Name, info));
        }

        return ret;
    }

    public static void OnMaterialAssetCreated(DigitalTwinMaker.MaterialAsset.MaterialAsset material)
    {
        try
        {
            onAssetMaterialCreated.Invoke(material);
        }
        catch (Exception e)
        {
            Debug.LogError("OnMaterialAssetCreated Exception : \n" + e.StackTrace);
        }
    }

    public static void OnMaterialAssetDeleted(DigitalTwinMaker.MaterialAsset.MaterialAsset material)
    {
        try
        {
            onAssetMaterialDestroyed.Invoke(material);
        }
        catch (Exception e)
        {
            Debug.LogError("OnMaterialAssetDeleted Exception : \n" + e.StackTrace);
        }
    }

    #endregion

    #region ScriptableObject

    public class ScriptableObjectAssetInformation : JsonEntity
    {
        public string id = "";
        public string label = "";
        public string classInspectorFullName = "";
        public bool hideInAsset = false;
        public string pathInExporer = "";
        public string assetName = "";
    }

    private static readonly Dictionary<Type, ScriptableObjectAssetInspector> scriptableObjectAssetInspectorMap = new();

    public static List<ScriptableObjectAssetInformation> GetScriptableObjectAssets()
    {
        var scriptableObjectAssetsList = new List<ScriptableObjectAssetInformation>();

        scriptableObjectAssetInspectorMap.Clear();
        foreach (Type inspector in TwinPlayer.GetEnumerableOfType<ScriptableObjectAssetInspector>())
            foreach (object attribute in inspector.GetCustomAttributes(false))
                if (attribute is ScriptableObjectAssetInspectorAttribute ScriptableObjectInspectorAttribute)
                    scriptableObjectAssetInspectorMap[ScriptableObjectInspectorAttribute.type] = (ScriptableObjectAssetInspector)Activator.CreateInstance(inspector);

        foreach (ScriptableObjectAsset scriptableObjectAsset in ScriptableObjectAssetManager.Instance.GetScriptableObjectAssets())
        {
            scriptableObjectAssetsList.Add(GetScriptableObjectAsset(scriptableObjectAsset));
        }

        return scriptableObjectAssetsList;
    }

    public static ScriptableObjectAssetInformation GetScriptableObjectAsset(ScriptableObjectAsset scriptableObjectAsset)
    {
        var scriptableObjectAssetInformation = new ScriptableObjectAssetInformation
        {
            id = scriptableObjectAsset.id,
            pathInExporer = scriptableObjectAsset.pathInExplorer
        };
        scriptableObjectAssetInformation.label = scriptableObjectAsset?.Information?.name;
        bool labelWasSet = scriptableObjectAssetInformation.label != null;

        string className = scriptableObjectAsset.GetType().FullName;
        scriptableObjectAssetInformation.classInspectorFullName = componentInspectorMap.ContainsKey(className) ? componentInspectorMap[className] : null;

        Type type = scriptableObjectAsset.GetType();
        foreach (object attribute in type.GetCustomAttributes(false))
        {
            if (attribute is ScriptableObjectLabel scriptableObjectLabel && !labelWasSet)
                scriptableObjectAssetInformation.label = scriptableObjectLabel.Label;
            else if (attribute is HiddenScriptableObject hiddenScriptableObject)
            {
                scriptableObjectAssetInformation.hideInAsset = hiddenScriptableObject.HideInAsset;
            }
        }

        if (scriptableObjectAssetInformation.label == "")
        {
            scriptableObjectAssetInformation.label = TwinPlayer.AddSpacesToSentence(type.ToString(), true);
        }

        if (!labelWasSet)
            scriptableObjectAsset.Information.name = scriptableObjectAssetInformation.label;

        return scriptableObjectAssetInformation;
    }

    public static List<(string, Action<string>)> GetScriptableObjectType()
    {
        List<(Type type, string label, AssetScriptableObjectAssetInformation info)> l = GetScriptableObjectAssetType();
        return l.Select(c => CreateScriptableObjectAsset(c.type, c.label, c.info)).ToList();
    }

    private static (string, Action<string>) CreateScriptableObjectAsset(Type type, string label, AssetScriptableObjectAssetInformation info)
    {
        return (label, (s) =>
        {
            ScriptableObjectAsset mat = DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectAssetCreator.CreateScriptableObjectAsset(type, s, info);
        }
        );
    }

    public static void DuplicateScriptableObjectAsset(ScriptableObjectAssetInformation information, string name)
    {
        ScriptableObjectAsset asset = ScriptableObjectAssetManager.Instance.GetScriptableObjectAsset(information.id);
        ScriptableObjectAssetCreator.DuplicateScriptableObjectAsset(asset, name);
    }

    public static void DeleteScriptableObjectAsset(ScriptableObjectAssetInformation information)
    {
        ScriptableObjectAsset asset = ScriptableObjectAssetManager.Instance.GetScriptableObjectAsset(information.id);
        ScriptableObjectAssetManager.Instance.DeleteScriptableObjectAsset(asset);
    }

    public static (ScriptableObjectAsset, ScriptableObjectAssetInspector) GetScriptableObjectInspector(ScriptableObjectAssetInformation information)
    {
        ScriptableObjectAsset asset = ScriptableObjectAssetManager.Instance.GetScriptableObjectAsset(information.id);
        Type t = asset.GetType();
        return (asset, scriptableObjectAssetInspectorMap.ContainsKey(t) ? scriptableObjectAssetInspectorMap[t] : null);
    }

    /// <summary>
    /// Get all the connectors that can be created.
    /// </summary>
    /// <returns>List of (type, label) of the connectors that can be created.</returns>
    public static List<(Type type, string label, AssetScriptableObjectAssetInformation info)> GetScriptableObjectAssetType()
    {
        List<Type> lst = TwinPlayer.GetEnumerableOfScriptableObjectAssetType();
        var ret = new List<(Type type, string label, AssetScriptableObjectAssetInformation info)>();
        foreach (Type t in lst)
        {
            string label = null;
            string modId = null;
            foreach (object attribute in t.GetCustomAttributes(false))
            {
                if (attribute is DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectLabel l)
                {
                    label = l.Label;
                }
                else if (attribute is DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectModId Mod)
                {
                    modId = Mod.Id;
                }
            }

            var info = new AssetScriptableObjectAssetInformation(null, null, modId, label, null);

            ret.Add((t, label ?? t.Name, info));
        }

        return ret;
    }

    public static void OnScriptableObjectAssetCreated(DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectAsset scriptableObject)
    {
        try
        {
            onAssetScriptableObjectCreated.Invoke(scriptableObject);
        }
        catch (Exception e)
        {
            Debug.LogError("OnScriptableObjectAssetCreated Exception : \n" + e.StackTrace);
        }
    }

    public static void OnScriptableObjectAssetDeleted(DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectAsset scriptableObject)
    {
        try
        {
            onAssetScriptableObjectDestroyed.Invoke(scriptableObject);
        }
        catch (Exception e)
        {
            Debug.LogError("OnScriptableObjectAssetDeleted Exception : \n" + e.StackTrace);
        }
    }

    #endregion

    #region Tools

    public class ToolInformation : JsonEntity
    {
        public string type = "";
        public string label = "";
    }

    /// <summary>
    /// Get all components that can be added to the scene.
    /// </summary>
    /// <returns>List of component that can be created.</returns>
    public static List<ToolInformation> GetTools()
    {
        var tools = new List<ToolInformation>();

        List<Type> lst = TwinPlayer.GetEnumerableOfType<EditionTool>();

        foreach (Type type in lst)
        {
            if (type == typeof(EmptyTool))
                continue;

            var toolInformation = new ToolInformation
            {
                type = type.ToString()
            };

            // Researching attributes in the component
            foreach (object attribute in type.GetCustomAttributes(false))
            {
                if (attribute is ToolLabel label)
                    toolInformation.label = label.Label;
            }

            if (toolInformation.label == "")
            {
                toolInformation.label = TwinPlayer.AddSpacesToSentence(type.ToString(), true);
            }

            tools.Add(toolInformation);
        }

        return tools;
    }

    #endregion

    #region Layer System

    /// <summary>
    /// Create a new layer.
    /// </summary>
    /// <param name="name">Name of the new layer.</param>
    public static void CreateLayer(string name, int id = -1)
    {
        if (string.IsNullOrWhiteSpace(name))
            return;

        var layer = new Layer(name, id);

        UndoRedoManager.AddUndo(new LayerCreateUndoRedoAction(layer));
    }

    /// <summary>
    /// Remove a layer.
    /// </summary>
    /// <param name="layer">Layer to be removed.</param>
    public static void RemoveLayer(Layer layer)
    {
        if (layer == null)
            return;

        UndoRedoManager.AddUndo(new LayerDeleteUndoRedoAction(layer));

        layer.GetDeleted();
    }

    /// <summary>
    /// Get all existing layers.
    /// </summary>
    /// <returns>List of all existing layers.</returns>
    public static IEnumerable<Layer> GetAllLayers()
    {
        return TwinPlayer.Instance.GetAllLayers();
    }

    /// <summary>
    /// Get all ImportedLayers.
    /// </summary>
    /// <returns>List of all existing imported layers.</returns>
    public static IEnumerable<ConnectorLayer> GetAllImportedLayers()
    {
        return TwinPlayer.Instance.GetAllConnectorLayers();
    }

    /// <summary>
    /// Get all CustomLayers.
    /// </summary>
    /// <returns>List of all existing custom layers.</returns>
    public static IEnumerable<Layer> GetAllCustomLayers()
    {
        return TwinPlayer.Instance.GetAllCustomLayers();
    }

    /// <summary>
    /// Rename a layer.
    /// </summary>
    /// <param name="layer">Layer to be renamed.</param>
    /// <param name="newName">New name of the layer.</param>
    public static void RenameLayer(Layer layer, string newName)
    {
        if (layer == null || string.IsNullOrWhiteSpace(newName))
            return;

        UndoRedoManager.AddUndo(new LayerRenameUndoRedoAction(layer));

        layer.Rename(newName);
    }

    #endregion

    #region View System

    /// <summary>
    /// Create a View
    /// </summary>
    /// <param name="name">Name of the view.</param>
    public static void CreateView(string name) // TODO UNDO/REDO
    {
        var view = new View(name);

        view.SetRoot(new ViewNode(name));
    }

    /// <summary>
    /// Remove a view.
    /// </summary>
    /// <param name="view">View to be removed.</param>
    public static void RemoveView(View view) // TODO UNDO/REDO
    {
        view.GetDeleted();
    }

    /// <summary>
    /// Get all views.
    /// </summary>
    /// <returns>List of all existing views.</returns>
    public static IEnumerable<View> GetViews()
    {
        return TwinPlayer.Instance.GetAllViews();
    }

    /// <summary>
    /// Rename a view.
    /// </summary>
    /// <param name="view">View to be renamed.</param>
    /// <param name="newName">New name.</param>
    public static void RenameView(View view, string newName) // TODO UNDO/REDO
    {
        view.Rename(newName);
    }

    #endregion

    #region View Node System

    /// <summary>
    /// Add a node to another node.
    /// </summary>
    /// <param name="name">Name of the new node.</param>
    /// <param name="parent">Node parent.</param>
    /// <param name="position">Child position inside the new parent.</param>
    public static void AddNode(string name, ViewNode parent, int position = -1) // TODO UNDO/REDO
    {
        parent.AddNode(new ViewNode(name), position);
    }

    /// <summary>
    /// Delete a node.
    /// </summary>
    /// <param name="node">Node to be deleted.</param>
    public static void DeleteNode(ViewNode node) // TODO UNDO/REDO
    {
        node.GetDeleted();
    }

    /// <summary>
    /// Set the type of a node.
    /// </summary>
    /// <param name="node">Node to change the type of.</param>
    /// <param name="type">New type.</param>
    public static void SetNodeType(ViewNode node, ViewNode.NODE_TYPE type) // TODO UNDO/REDO
    {
        node.SetType(type);
    }

    /// <summary>
    /// Associate the layer of the node.
    /// </summary>
    /// <param name="node">Node to change the layer of.</param>
    /// <param name="layer">Layer associated to the node.</param>
    public static void SetNodeCustomLayer(ViewNode node, Layer layer) // TODO UNDO/REDO
    {
        node.SetCustomLayer(layer);
    }

    /// <summary>
    /// Associate the imported layer of the node.
    /// </summary>
    /// <param name="node">Node to change the layer of.</param>
    /// <param name="layer">Imported layer associated to the node.</param>
    public static void SetNodeImportedLayer(ViewNode node, ConnectorLayer layer) // TODO UNDO/REDO
    {
        node.SetImportedLayer(layer);
    }

    /// <summary>
    /// Set the SQL of the node.
    /// </summary>
    /// <param name="node">Node to change the sql of.</param>
    /// <param name="sql">SQL set to the node.</param>
    public static void SetNodeSqlRequest(ViewNode node, string sql) // TODO UNDO/REDO
    {
        node.SetSQLRequest(sql);
    }

    #endregion

    #region Preview Loaded

    /// <summary>
    /// Function called when the preview of an AbstractAsset has been loaded.
    /// </summary>
    /// <param name="obj">AbstractAsset which preview finished loading.</param>
    public static void OnPreviewLoaded(AbstractAsset obj)
    {
        obj.OnPreviewLoaded();
    }

    #endregion

    #region Isolate

    private static readonly Dictionary<AbstractAsset, AbstractComponent> materialIsolatedObjects = new();
    private static readonly List<AbstractAsset> isolatedObjects = new();

    /// <summary>
    /// Isolate a list of AbstractAsset
    /// </summary>
    /// <param name="objects">List of AbstractAsset to be isolated.</param>
    public static void Isolate(List<AbstractAsset> objects)
    {
        if (objects == null)
            return;

        // Can be improved for performance.
        if (materialIsolatedObjects.Count > 0)
            UnIsolate();

        var toIsolate = new HashSet<Listable>(TwinPlayer.Instance.GetAllParts());
        toIsolate.UnionWith(TwinPlayer.Instance.GetAllAssets());

        foreach (AbstractAsset asset in objects)
        {
            if (toIsolate.Contains(asset))
            {
                toIsolate.Remove(asset);
                toIsolate.ExceptWith(asset.GetChildsRecursive());
            }
        }

        foreach (AbstractAsset asset in TwinPlayer.Instance.nonIsolable.Values)
        {
            if (toIsolate.Contains(asset))
            {
                toIsolate.Remove(asset);
                toIsolate.ExceptWith(asset.GetChildsRecursive());
            }
        }

        foreach (Listable listable in toIsolate)
        {
            AddMaterialIsolatedTo((AbstractAsset)listable);
        }

        isolatedObjects.AddRange(objects);

        UndoRedoManager.AddUndo(new IsolateUndoRedoAction(isolatedObjects));
    }

    public static void AddMaterialIsolatedTo(AbstractAsset asset)
    {
        AbstractComponent component = new MaterialIsolated();

        asset.AddComponent(component);

        materialIsolatedObjects.Add(asset, component);
    }

    /// <summary>
    /// UnIsolate the list of AbstractAsset that are currently isolated.
    /// </summary>
    public static void UnIsolate()
    {
        foreach (AbstractAsset asset in materialIsolatedObjects.Keys)
            if (asset != null)
                asset.RemoveComponent(materialIsolatedObjects[asset]);

        UndoRedoManager.AddUndo(new UnisolateUndoRedoAction(isolatedObjects));

        materialIsolatedObjects.Clear();
        isolatedObjects.Clear();
    }

    #endregion

    #region Undo / Redo

    public static void Undo()
    {
        UndoRedoManager.Undo();
    }

    public static void Redo()
    {
        UndoRedoManager.Redo();
    }

    public static void AddSketcherUndo()
    {
        UndoRedoManager.AddUndo(new SketcherUndoRedoAction());
    }

    public static bool HasUndo()
    {
        return UndoRedoManager.HasUndo();
    }

    public static bool HasRedo()
    {
        return UndoRedoManager.HasRedo();
    }

    #endregion

    #region Process Operations/Events

    /// <summary>
    /// Returns all possible operations in the project        
    /// <returns>(operation.id, operation.name)</returns>
    public static List<(string, string)> GetAllOperations()
    {
        return ProcessOperationManager.GetAllOperations();
    }

    #endregion

    internal static void ClearAllEvents()
    {
        onProjectLoadStarted.RemoveAllListeners();
        onProjectLoadFinished.RemoveAllListeners();
        onProjectLoadDiffStarted.RemoveAllListeners();
        onProjectLoadDiffFinished.RemoveAllListeners();
        onLoadStarted.RemoveAllListeners();
        onLoadFinished.RemoveAllListeners();

        onStartUnsavedLocalDiffs.RemoveAllListeners();

        onFactoryAuthenticationRequired.RemoveAllListeners();
        onFactoryAuthenticationSuccess.RemoveAllListeners();
        onFactoryAuthenticationFailure.RemoveAllListeners();

        onFactoryAuthenticationEndeed.RemoveAllListeners();

        onlockViewRequired.RemoveAllListeners();

        onLicenseRequired.RemoveAllListeners();
        onLicenseUpdated.RemoveAllListeners();

        onConnectorTypeModified.RemoveAllListeners();
        onConnectorAdded.RemoveAllListeners();
        onConnectorDeleted.RemoveAllListeners();
        onAddonUpdated.RemoveAllListeners();

        onResourceAdded.RemoveAllListeners();
        onResourceModified.RemoveAllListeners();
        onResourceDeleted.RemoveAllListeners();

        onMultiEditionStart.RemoveAllListeners();
        onMultiEditionEnd.RemoveAllListeners();

        onAssetAdded.RemoveAllListeners();
        onAssetComponentAdded.RemoveAllListeners();
        onAssetComponentRemoved.RemoveAllListeners();
        onAssetPositionAsChildModified.RemoveAllListeners();
        onAssetLabelModified.RemoveAllListeners();
        onAssetAlwaysVisibleModified.RemoveAllListeners();
        onAssetFailedToLoadModified.RemoveAllListeners();
        onAssetPositionModified.RemoveAllListeners();
        onAssetRotationModified.RemoveAllListeners();
        onAssetScaleModified.RemoveAllListeners();
        onAssetImmersiveOnlyModified.RemoveAllListeners();
        onAssetTraversableModified.RemoveAllListeners();
        onAssetBlockingInteractionModified.RemoveAllListeners();
        onAssetPartOfNavMeshModified.RemoveAllListeners();
        onAssetVisibleModified.RemoveAllListeners();
        onAssetIndicatorDisplayModified.RemoveAllListeners();
        onAssetIndicatorDeltaModified.RemoveAllListeners();
        onAssetMaterialOverrideStateModified.RemoveAllListeners();
        onAssetMaterialCreated.RemoveAllListeners();
        onAssetMaterialDestroyed.RemoveAllListeners();
        onAssetScriptableObjectCreated.RemoveAllListeners();
        onAssetScriptableObjectDestroyed.RemoveAllListeners();
        onAssetMaterialAdded.RemoveAllListeners();
        onAssetMaterialRemoved.RemoveAllListeners();
        onAssetPositionTransformModifiableModified.RemoveAllListeners();
        onAssetRotationTransformModifiableModified.RemoveAllListeners();
        onAssetScaleTransformModifiableModified.RemoveAllListeners();
        onAssetAddChild.RemoveAllListeners();
        onAssetRemoveChild.RemoveAllListeners();
        onAssetParentChanged.RemoveAllListeners();
        onAssetDataSourceAdded.RemoveAllListeners();
        onAssetDataSourceRemoved.RemoveAllListeners();
        onAssetConnectorModified.RemoveAllListeners();
        onProductFullyLoaded.RemoveAllListeners();
        onAssetRemoved.RemoveAllListeners();

        onComponentAdded.RemoveAllListeners();
        onComponentModified.RemoveAllListeners();
        onComponentRemoved.RemoveAllListeners();

        onMaterialModified.RemoveAllListeners();
        onScriptableObjectModified.RemoveAllListeners();

        onUMI3DServerSettingsChanged.RemoveAllListeners();
        onUMI3DLaunched.RemoveAllListeners();
        onUMI3DStopped.RemoveAllListeners();

        onLayerAdded.RemoveAllListeners();
        onLayerModified.RemoveAllListeners();
        onLayerRemoved.RemoveAllListeners();

        onViewAdded.RemoveAllListeners();
        onViewModified.RemoveAllListeners();
        onViewRemoved.RemoveAllListeners();

        onViewNodeAdded.RemoveAllListeners();
        onViewNodeModified.RemoveAllListeners();
        onViewNodeRemoved.RemoveAllListeners();

        onConsoleLog.RemoveAllListeners();

        onSketcherUndo.RemoveAllListeners();
        onSketcherRedo.RemoveAllListeners();
        onUndoRedoChanged.RemoveAllListeners();

        onLoadingProgress.RemoveAllListeners();

        onUILoaded.RemoveAllListeners();

        onReset.RemoveAllListeners();
    }
}
