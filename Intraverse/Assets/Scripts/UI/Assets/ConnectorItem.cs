using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.Modding.Import;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{

    /// <summary>
    /// This class represents all AssetsLibraryItem which are connectors : TwinAssetConnector, ProductConnector
    /// TODO : IOT COnnector + Data source connector.
    /// </summary>
    public class ConnectorItem : AssetsLibraryItem
    {
        private const string DEFAULT_CONNECTOR_ID = "Sketcher assets";
        public AbstractConnector Connector { get; private set; } //Can be null for a folder

        /// <summary>
        /// Used when a connector is loaded from save
        /// </summary>
        /// <param name="connector"></param>
        public ConnectorItem(string name, string id, bool canModify) : base(name, id, canModify && id != DEFAULT_CONNECTOR_ID)
        {
            Init();
        }

        public void SetConnector(AbstractConnector connector)
        {
            this.Connector = connector;
            GetInformationFromConnector(false);
        }

        /// <summary>
        /// Used when a new connector is added
        /// </summary>
        /// <param name="connector"></param>
        public ConnectorItem(AbstractConnector connector, bool canModify) : base(connector.GetName(), connector.connectorId, canModify && connector.connectorId != DEFAULT_CONNECTOR_ID)
        {
            Init();
            SetConnector(connector);
        }

        private void Init()
        {
            this.CanReceiveElementByDragAndDrop = false;

            this.Foldout = UIManager.Instance.assetsPanel.CreateAssetsLibraryItem(this, AssetExplorerResource.FindIcon("ConnectorOnline"));
            this.defaultIcon = (AssetExplorerResource.FindIcon("ConnectorOnlineExplorer"));
            this.shouldBeSaved = true;
        }

        /// <summary>
        /// Updates the content of a ConnectorItem by clearing all its previous children and add the new ones get from the server.
        /// </summary>
        public void GetInformationFromConnector(bool select = true)
        {
            bool validConnector = false;
            Action action = () =>
            {
                if (select)
                {
                    SketchAPI.UnSelectAllAssetsExplorerItems();
                    base.Select(true);
                }
            };

            if (this.Connector is IAssetConnector twinAssetConnector)
            {
                validConnector = true;
                Action tmp = action;
                action = () =>
                {

                    if (twinAssetConnector is IPlmConnector plmConnector)
                    {
                        SketchAPI.GetProducts(plmConnector, (products) =>
                        {
                            SetProducts(products);
                            tmp.Invoke();
                        },
                        OnGetInformationFailed);
                    }
                    //IPLMConnector can store both product and twinasset
                    SketchAPI.GetAssets(twinAssetConnector,
                        (assets) =>
                        {
                            SetAssets(assets);
                            tmp.Invoke();
                        },
                        OnGetInformationFailed);

                };
            }

            if (this.Connector is IAssetComponentConnector ComponentConnector)
            {
                validConnector = true;
                Action tmp = action;
                action = () =>
                {
                    SketchAPI.GetComponentAssets(ComponentConnector,
                        (assets) =>
                        {
                            SetComponentAssets(assets);
                            tmp.Invoke();
                        },
                        OnGetInformationFailed);
                };
            }

            if (this.Connector is IDataSourceConnector dataSourceConnector)
            {
                validConnector = true;
                Action tmp = action;
                action = () =>
                {
                    if (this.Connector is IIotConnector iotConnector)
                    {
                        SketchAPI.GetThings(iotConnector,
                            (things) =>
                            {
                                SetThings(things);
                                tmp.Invoke();
                            },
                            OnGetInformationFailed);
                    }
                    else
                    {
                        SketchAPI.GetDataSources(dataSourceConnector,
                            OnGetInformationFailed);
                        tmp.Invoke();
                    }
                };
            }

            if (validConnector)
            {
                ClearChildren();

                action?.Invoke();
            }
            else
                throw new System.NotImplementedException($"Missing case for {this.Connector}");
        }

        /// <summary>
        /// Callback called when this.GetInformationFromConnector fails.
        /// </summary>
        /// <param name="error"></param>
        private void OnGetInformationFailed(WebRequestError error)
        {
            SketchAPI.DeleteConnector(this.Connector);

            if (error == WebRequestError.FailedToAnalyze)
                SketchAPI.InformationLoadingFailed(this.AssetName + " couldn't be loaded. Check logs for more information.");
            else
                SketchAPI.InformationLoadingFailed("Data from " + this.AssetName + " server couldn't be loaded. Please check your internet connection and make sure the server is online.");
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = UIManager.Instance.assetsPanel.CreateClickableAssetExplorerUIItem(this);
            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        /// <summary>
        /// Used if the connector is a TwinAssetConnector
        /// </summary>
        /// <param name="assetsInformation"></param>
        public void SetAssets(List<AssetInformation> assetsInformation)
        {
            foreach (AssetInformation info in assetsInformation)
            {
                AssetItem newAssetItem;
                if (info is PoseAssetInformation)
                    newAssetItem = new AssetPoseItem(info, false);
                else
                    newAssetItem = new AssetItem(info, false);

                newAssetItem.SetIcon(info.icon);

                AssetsLibraryItem parent = UIManager.Instance.assetsPanel.CreateSubFolders(this, info.pathInExplorer);

                parent.AddChild(newAssetItem);
            }
        }

        /// <summary>
        /// Used if the connector is a ComponentConnector
        /// </summary>
        /// <param name="assetsInformation"></param>
        public void SetComponentAssets(List<AssetComponentInformation> assetsInformation)
        {
            foreach (AssetComponentInformation info in assetsInformation)
            {
                var newAssetItem = new ComponentItem(info, false);
                AssetsLibraryItem parent = this;

                if (info is ComponentModAsset componentMod)
                {
                    string path = componentMod.info.assetPath;
                    parent = UIManager.Instance.assetsPanel.CreateSubFolders(this, path);
                }

                parent.AddChild(newAssetItem);
            }
        }

        public void SetProducts(List<ProductInformation> productsInformation)
        {
            foreach (ProductInformation info in productsInformation)
            {
                ProductItem productItem = (info is DownloadableProductInformation d) ? new DownloadableProductItem(d, false) : new ProductItem(info, false);
                productItem.SetIcon(info.icon);
                AssetsLibraryItem parent = UIManager.Instance.assetsPanel.CreateSubFolders(this, info.pathInExplorer);

                parent.AddChild(productItem);
            }
        }

        public void SetThings(List<GenericThing> things)
        {
            foreach (AbstractAssetItem child in this.children.ToList())
                if (child is ThingItem)
                    RemoveChild(child);

            foreach (GenericThing thing in things)
            {
                var thingItem = new ThingItem(this.Connector, thing, false);
                AddChild(thingItem);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="updateAssetExplorer"></param>
        public override void InitDelete(bool updateAssetExplorer = true)
        {
            SketchAPI.DeleteConnector(this.Connector);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override bool CanInitDelete()
        {
            if (AssetName == "Sketcher assets")
                return false;
            else
                return true;
        }

        public void ClearChildren()
        {
            foreach (AbstractAssetItem child in GetChildren().ToList())
            {
                child.Delete(false);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="resfreshUI"></param>
        public override void Select(bool resfreshUI = false)
        {
            if (AssetName != "Sketcher assets")
            {
                GetInformationFromConnector(resfreshUI);
            }

            base.Select(resfreshUI);
        }
    }
}
