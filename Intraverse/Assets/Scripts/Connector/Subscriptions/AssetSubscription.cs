using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Connector
{

    public class AssetSubscription : AbstractSubscription
    {
        protected bool subscribedToGetAssets;
        protected float intervalBetweenGetAssets;
        protected Action<List<AssetInformation>> assetsCallback;
        protected Action<WebRequestError> assetsErrorCallback;

        public AssetSubscription(IConnector connector,
            bool subscriptionToGetAssets, float intervalBetweenGetAssets,
            Action<List<AssetInformation>> getAssetsCallback, Action<WebRequestError> getAssetsErrorCallback)
            : base(connector)
        {
            this.subscribedToGetAssets = subscriptionToGetAssets;

            this.intervalBetweenGetAssets = intervalBetweenGetAssets;

            this.assetsCallback = getAssetsCallback;

            this.assetsErrorCallback = getAssetsErrorCallback;
        }

        /// <summary>
        /// Get the subscribedToGetAssets property.
        /// </summary>
        /// <returns>If it is subscribed to GetAssets.</returns>
        public bool GetSubscribedToGetAssets()
        {
            return this.subscribedToGetAssets;
        }

        /// <summary>
        /// Get the intervalBetweenGetAssets property.
        /// </summary>
        /// <returns>The interval in seconds between GetAssets calls.</returns>
        public float GetIntervalBetweenGetAssets()
        {
            return this.intervalBetweenGetAssets;
        }

        /// <summary>
        /// Get the assetsCallback property.
        /// </summary>
        /// <returns>The callback to call in GetAssets.</returns>
        public Action<List<AssetInformation>> GetAssetsCallback()
        {
            return this.assetsCallback;
        }

        /// <summary>
        /// Get the assetsErrorCallback property.
        /// </summary>
        /// <returns>The callback to call if an error occurs in GetAssets.</returns>
        public Action<WebRequestError> GetAssetsErrorCallback()
        {
            return this.assetsErrorCallback;
        }
    }
}