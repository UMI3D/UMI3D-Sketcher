using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Connector
{

    public class PlmSubscription : AssetSubscription
    {
        protected bool subscribedToGetProducts;
        protected float intervalBetweenGetProducts;
        protected Action<List<ProductInformation>> productsCallback;
        protected Action<WebRequestError> productsErrorCallback;

        public PlmSubscription(IConnector connector,
            bool subscriptionToGetProducts, float intervalBetweenGetProducts,
            Action<List<ProductInformation>> getProductsCallback, Action<WebRequestError> getProductsErrorCallback,
            bool subscriptionToGetAssets, float intervalBetweenGetAssets,
            Action<List<AssetInformation>> getAssetsCallback, Action<WebRequestError> getAssetsErrorCallback)
            : base(connector, subscriptionToGetAssets, intervalBetweenGetAssets, getAssetsCallback, getAssetsErrorCallback)
        {
            this.subscribedToGetProducts = subscriptionToGetProducts;

            this.intervalBetweenGetProducts = intervalBetweenGetProducts;

            this.productsCallback = getProductsCallback;

            this.productsErrorCallback = getProductsErrorCallback;
        }

        /// <summary>
        /// Get the subscribedToGetProducts property.
        /// </summary>
        /// <returns>If it is subscribed to GetProducts.</returns>
        public bool GetSubscribedToGetProducts()
        {
            return this.subscribedToGetProducts;
        }

        /// <summary>
        /// Get the intervalBetweenGetProducts property.
        /// </summary>
        /// <returns>The interval in seconds between GetProducts calls.</returns>
        public float GetIntervalBetweenGetProducts()
        {
            return this.intervalBetweenGetProducts;
        }

        /// <summary>
        /// Get the productsCallback property.
        /// </summary>
        /// <returns>The callback to call in GetProducts.</returns>
        public Action<List<ProductInformation>> GetProductsCallback()
        {
            return this.productsCallback;
        }

        /// <summary>
        /// Get the productsErrorCallback property.
        /// </summary>
        /// <returns>The callback to call if an error occurs in GetProducts.</returns>
        public Action<WebRequestError> GetProductsErrorCallback()
        {
            return this.productsErrorCallback;
        }
    }
}