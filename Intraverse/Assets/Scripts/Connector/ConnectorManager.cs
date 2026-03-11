using DigitalTwinMaker.Scene;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalTwinMaker.Connector
{

    public class ConnectorManager : inetum.unityUtils.SingleBehaviour<ConnectorManager>
    {

        public Dictionary<string, AbstractConnector> connectorDictionary = new();
        public Dictionary<AbstractConnector, List<AbstractSubscription>> subscriptionDictionary = new();

        /// <summary>
        /// Add a connector to the manager. If a connector with the same ConnectorId exists, it won't be added and will return false.
        /// </summary>
        /// <param name="connector">The connector to add to the manager.</param>
        /// <parm name="signalPlayAPI">Signal the PlayAPI of the new connector.</parm>
        /// <returns>Either true if the connector didn't exist and was added, or false if the connector already exists.</returns>
        public bool AddConnector(AbstractConnector connector, bool signalPlayAPI = true)
        {
            if (this.connectorDictionary.ContainsKey(connector.connectorId))
            {
                Console.Log("A Connector with the id <b>" + connector.connectorId + "</b> already exist.", LOG_SEVERITY.Medium);

                return false;
            }

            this.connectorDictionary.Add(connector.connectorId, connector);

            if (signalPlayAPI)
                PlayAPI.OnConnectorAdded(connector);

            return true;
        }

        /// <summary>
        /// Delete a connector.
        /// </summary>
        /// <param name="connector"></param>
        public void DeleteConnector(AbstractConnector connector)
        {
            try
            {
                connector.OnDelete();
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError("Impossible to remove connector " + connector.GetName());
                UnityEngine.Debug.LogException(ex);
            }

            if (this.subscriptionDictionary.ContainsKey(connector))
                foreach (AbstractSubscription sub in this.subscriptionDictionary[connector])
                    sub.Unsubscribe();

            this.subscriptionDictionary.Remove(connector);
            this.connectorDictionary.Remove(connector.connectorId);

            PlayAPI.OnConnectorDeleted(connector);

            TwinMemoryDiff.Instance.AddToDeleteDiff(connector.GetDiffDelete());
        }

        /// <summary>
        /// Get the connector by its connectorId.
        /// </summary>
        /// <param name="connectorId">The Id of the connector.</param>
        /// <returns>The connector.</returns>
        public AbstractConnector GetConnector(string connectorId)
        {
            if (connectorId == null)
                return null;

            if (this.connectorDictionary.ContainsKey(connectorId))
                return this.connectorDictionary[connectorId];

            return null;
        }

        /// <summary>
        /// Get all the managed connectors.
        /// </summary>
        /// <returns>A Collection of all the connectors currently managed.</returns>
        public ICollection<AbstractConnector> GetConnectors()
        {
            return this.connectorDictionary.Values;
        }

        /// <summary>
        /// Subscribe to a connector, to receive new pulls every time there is one, or every interval given.
        /// </summary>
        /// <param name="connector">The connector to subscribe to.</param>
        /// <param name="subscriptionToGetDataSources">If you want to subscribe to receive update on dataSources.</param>
        /// <param name="intervalBetweenGetDataSources">The interval at which you pull the new update on dataSources in seconds.</param>
        /// <param name="getDataSourcesCallback">The callback to use the updated list of dataSources.</param>
        /// <param name="getDataSourcesErrorCallback">The callback to use if an error occur during the pull of new dataSources.</param>
        /// <returns>The subscription, so that you can Unsubscribe or keep track of your subscription.</returns>
        public DataSourceSubscription CreateSubscription(IDataSourceConnector iConnector, bool subscriptionToGetDataSources, float intervalBetweenGetDataSources,
                                                         Action<List<DataSource>> getDataSourcesCallback, Action<WebRequestError> getDataSourcesErrorCallback)
        {
            if (iConnector is AbstractConnector connector)
            {

                var sub = new DataSourceSubscription(connector, subscriptionToGetDataSources, intervalBetweenGetDataSources, getDataSourcesCallback, getDataSourcesErrorCallback);

                if (this.subscriptionDictionary.ContainsKey(connector))
                    this.subscriptionDictionary[connector].Add(sub);
                else
                    this.subscriptionDictionary.Add(connector, new List<AbstractSubscription> { sub });

                return sub;
            }

            return null;
        }

        /// <summary>
        /// Subscribe to a connector, to receive new pulls every time there is one, or every interval given.
        /// </summary>
        /// <param name="connector">The connector to subscribe to.</param>
        /// <param name="subscriptionToGetAssets">If you want to subscribe to receive update on assets.</param>
        /// <param name="intervalBetweenGetAssets">The interval at which you pull the new update on assets in seconds.</param>
        /// <param name="getAssetsCallback">The callback to use the updated list of assets.</param>
        /// <param name="getAssetsErrorCallback">The callback to use if an error occur during the pull of new assets.</param>
        /// <returns>The subscription, so that you can Unsubscribe or keep track of your subscription.</returns>
        public AssetSubscription CreateSubscription(IAssetConnector iConnector, bool subscriptionToGetAssets, float intervalBetweenGetAssets,
                                                    Action<List<AssetInformation>> getAssetsCallback, Action<WebRequestError> getAssetsErrorCallback)
        {
            if (iConnector is AbstractConnector connector)
            {
                var sub = new AssetSubscription(connector, subscriptionToGetAssets, intervalBetweenGetAssets, getAssetsCallback, getAssetsErrorCallback);

                if (this.subscriptionDictionary.ContainsKey(connector))
                    this.subscriptionDictionary[connector].Add(sub);
                else
                    this.subscriptionDictionary.Add(connector, new List<AbstractSubscription> { sub });

                return sub;
            }

            return null;
        }

        /// <summary>
        /// Subscribe to a connector, to receive new pulls every time there is one, or every interval given.
        /// </summary>
        /// <param name="connector">The connector to subscribe to.</param>
        /// <param name="subscriptionToGetProducts">If you want to subscribe to receive update on products.</param>
        /// <param name="intervalBetweenGetProducts">The interval at which you pull the new update on products in seconds.</param>
        /// <param name="getProductsCallback">The callback to use the updated list of products.</param>
        /// <param name="getProductsErrorCallback">The callback to use if an error occur during the pull of new products.</param>
        /// <param name="subscriptionToGetAssets">If you want to subscribe to receive update on assets.</param>
        /// <param name="intervalBetweenGetAssets">The interval at which you pull the new update on assets in seconds.</param>
        /// <param name="getAssetsCallback">The callback to use the updated list of assets.</param>
        /// <param name="getAssetsErrorCallback">The callback to use if an error occur during the pull of new assets.</param>
        /// <returns>The subscription, so that you can Unsubscribe or keep track of your subscription.</returns>
        public PlmSubscription CreateSubscription(IPlmConnector iConnector, bool subscriptionToGetProducts, float intervalBetweenGetProducts,
                                                Action<List<ProductInformation>> getProductsCallback, Action<WebRequestError> getProductsErrorCallback,
                                                bool subscriptionToGetAssets, float intervalBetweenGetAssets,
                                                Action<List<AssetInformation>> getAssetsCallback, Action<WebRequestError> getAssetsErrorCallback)
        {
            if (iConnector is AbstractConnector connector)
            {
                var sub = new PlmSubscription(connector, subscriptionToGetProducts, intervalBetweenGetProducts, getProductsCallback, getProductsErrorCallback, subscriptionToGetAssets, intervalBetweenGetAssets, getAssetsCallback, getAssetsErrorCallback);

                if (this.subscriptionDictionary.ContainsKey(connector))
                    this.subscriptionDictionary[connector].Add(sub);
                else
                    this.subscriptionDictionary.Add(connector, new List<AbstractSubscription> { sub });

                return sub;
            }

            return null;
        }

        /// <summary>
        /// Subscribe to a connector, to receive new pulls every time there is one, or every interval given.
        /// </summary>
        /// <param name="connector">The connector to subscribe to.</param>
        /// <param name="subscriptionToGetThings">If you want to subscribe to receive update on things.</param>
        /// <param name="intervalBetweenGetThings">The interval at which you pull the new update on things in seconds.</param>
        /// <param name="getThingsCallback">The callback to use the updated list of things.</param>
        /// <param name="getThingsErrorCallback">The callback to use if an error occur during the pull of new things.</param>
        /// <param name="subscriptionToGetDataSources">If you want to subscribe to receive update on dataSources.</param>
        /// <param name="intervalBetweenGetDataSources">The interval at which you pull the new update on dataSources in seconds.</param>
        /// <param name="getDataSourcesCallback">The callback to use the updated list of dataSources.</param>
        /// <param name="getDataSourcesErrorCallback">The callback to use if an error occur during the pull of new dataSources.</param>
        /// <returns>The subscription, so that you can Unsubscribe or keep track of your subscription.</returns>
        public IotSubscription CreateSubscription(IIotConnector iConnector,
                                                bool subscriptionToGetThings, float intervalBetweenGetThings,
                                                Action<List<GenericThing>> getThingsCallback, Action<WebRequestError> getThingsErrorCallback,
                                                bool subscriptionToGetDataSources, float intervalBetweenGetDataSources,
                                                Action<List<DataSource>> getDataSourcesCallback, Action<WebRequestError> getDataSourcesErrorCallback)
        {
            if (iConnector is AbstractConnector connector)
            {
                var sub = new IotSubscription(connector, subscriptionToGetThings, intervalBetweenGetThings, getThingsCallback, getThingsErrorCallback, subscriptionToGetDataSources, intervalBetweenGetDataSources, getDataSourcesCallback, getDataSourcesErrorCallback);

                if (this.subscriptionDictionary.ContainsKey(connector))
                    this.subscriptionDictionary[connector].Add(sub);
                else
                    this.subscriptionDictionary.Add(connector, new List<AbstractSubscription> { sub });

                return sub;
            }

            return null;
        }

        public void ResetTwin()
        {
            StopAllCoroutines();

            var connectorToDelete = this.connectorDictionary.Values.ToList();

            foreach (AbstractConnector connector in connectorToDelete)
            {
                DeleteConnector(connector);
            }

            connectorToDelete.Clear();

            this.connectorDictionary.Clear();
            this.subscriptionDictionary.Clear();
        }
    }
}
