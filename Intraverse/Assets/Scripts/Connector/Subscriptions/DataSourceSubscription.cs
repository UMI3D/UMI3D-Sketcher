using DigitalTwinMaker.Scene;
using System;
using System.Collections.Generic;



namespace DigitalTwinMaker.Connector
{

    public struct DataSourcePropertiesSub
    {
        public DataSource dataSource;
        public float intervalBetweenGetDataSourceProperties;
        public Action getDataSourcePropertiesCallback;
        public Action<WebRequestError> getDataSourcePropertiesErrorCallback;

        public DataSourcePropertiesSub(DataSource dataSource, float intervalBetweenGetDataSourceProperties,
            Action getDataSourcePropertiesCallback, Action<WebRequestError> getDataSourcePropertiesErrorCallback)
        {
            this.dataSource = dataSource;
            this.intervalBetweenGetDataSourceProperties = intervalBetweenGetDataSourceProperties;
            this.getDataSourcePropertiesCallback = getDataSourcePropertiesCallback;
            this.getDataSourcePropertiesErrorCallback = getDataSourcePropertiesErrorCallback;
        }
    }

    public struct DataSourcePropertyValueSub
    {
        public DataSource dataSource;
        public DataEntry dataEntry;
        public float intervalBetweenGetDataSourcePropertyValue;
        public Action getDataSourcePropertyValueCallback;
        public Action<WebRequestError> getDataSourcePropertyValueErrorCallback;

        public DataSourcePropertyValueSub(DataSource dataSource, DataEntry dataEntry, float intervalBetweenGetDataSourcePropertyValue,
            Action getDataSourcePropertyValueCallback, Action<WebRequestError> getDataSourcePropertyValueErrorCallback)
        {
            this.dataSource = dataSource;
            this.dataEntry = dataEntry;
            this.intervalBetweenGetDataSourcePropertyValue = intervalBetweenGetDataSourcePropertyValue;
            this.getDataSourcePropertyValueCallback = getDataSourcePropertyValueCallback;
            this.getDataSourcePropertyValueErrorCallback = getDataSourcePropertyValueErrorCallback;
        }
    }

    public class DataSourceSubscription : AbstractSubscription
    {
        protected bool subscribedToGetDataSources;
        protected float intervalBetweenGetDataSources;
        protected Action<List<DataSource>> dataSourcesCallback;
        protected Action<WebRequestError> dataSourcesErrorCallback;

        protected List<DataSourcePropertiesSub> dataSourcePropertiesSubscriptions = new List<DataSourcePropertiesSub>();
        protected List<DataSourcePropertyValueSub> dataSourcePropertyValueSubscriptions = new List<DataSourcePropertyValueSub>();

        public DataSourceSubscription(IConnector connector,
            bool subscriptionToGetDataSources, float intervalBetweenGetDataSources,
            Action<List<DataSource>> getDataSourcesCallback, Action<WebRequestError> getDataSourcesErrorCallback)
            : base(connector)
        {
            this.subscribedToGetDataSources = subscriptionToGetDataSources;

            this.intervalBetweenGetDataSources = intervalBetweenGetDataSources;

            this.dataSourcesCallback = getDataSourcesCallback;

            this.dataSourcesErrorCallback = getDataSourcesErrorCallback;
        }

        /// <summary>
        /// Add a subscription to the GetDataSourceProperties of a DataSource.
        /// </summary>
        /// <param name="dataSource">The DataSource to subscribe to.</param>
        /// <param name="intervalBetweenGetDataSourceProperties">The interval in seconds between each GetDataSourceProperties.</param>
        /// <param name="getDataSourcePropertiesCallback">The callback to use when successing at getting the new DataSource properties.</param>
        /// <param name="getDataSourcePropertiesErrorCallback">The callback to use when an error occur when getting the new DataSource properties.</param>
        public void AddGetDataSourceProperties(DataSource dataSource, float intervalBetweenGetDataSourceProperties, Action getDataSourcePropertiesCallback, Action<WebRequestError> getDataSourcePropertiesErrorCallback)
        {
            var sub = new DataSourcePropertiesSub(dataSource, intervalBetweenGetDataSourceProperties, getDataSourcePropertiesCallback, getDataSourcePropertiesErrorCallback);
            dataSourcePropertiesSubscriptions.Add(sub);
        }

        /// <summary>
        /// Add a subscription to the GetDataSourcePropertyValue of a DataEntry in a DataSource.
        /// </summary>
        /// <param name="dataSource">The DataSource to subscribe to.</param>
        /// <param name="dataEntry">The DataEntry to subscribe to.</param>
        /// <param name="intervalBetweenGetDataSourcePropertyValue">The interval in seconds between each GetDataSourcePropertyValue.</param>
        /// <param name="getDataSourcePropertyValueCallback">The callback to use when successing at getting the new DataSource property value.</param>
        /// <param name="getDataSourcePropertyValueErrorCallback">The callback to use when an error occur when getting the new DataSource property value.</param>
        public void AddGetDataSourcePropertyValue(DataSource dataSource, DataEntry dataEntry, float intervalBetweenGetDataSourceProperty, Action getDataSourcePropertyValueCallback, Action<WebRequestError> getDataSourcePropertyValueErrorCallback)
        {
            var sub = new DataSourcePropertyValueSub(dataSource, dataEntry, intervalBetweenGetDataSourceProperty, getDataSourcePropertyValueCallback, getDataSourcePropertyValueErrorCallback);
            dataSourcePropertyValueSubscriptions.Add(sub);
        }

        /// <summary>
        /// Get the subscribedToGetDataSources property.
        /// </summary>
        /// <returns>If it is subscribed to GetDataSources.</returns>
        public bool GetSubscribedToGetDataSources()
        {
            return subscribedToGetDataSources;
        }

        /// <summary>
        /// Get the intervalBetweenGetDataSources property.
        /// </summary>
        /// <returns>The interval in seconds between GetDataSources calls.</returns>
        public float GetIntervalBetweenGetDataSources()
        {
            return intervalBetweenGetDataSources;
        }

        /// <summary>
        /// Get the dataSourcesCallback property.
        /// </summary>
        /// <returns>The callback to call in GetDataSources.</returns>
        public Action<List<DataSource>> GetDataSourcesCallback()
        {
            return dataSourcesCallback;
        }

        /// <summary>
        /// Get the dataSourcesErrorCallback property.
        /// </summary>
        /// <returns>The callback to call if an error occurs in GetDataSources.</returns>
        public Action<WebRequestError> GetDataSourcesErrorCallback()
        {
            return dataSourcesErrorCallback;
        }

        /// <summary>
        /// Get the dataSourcePropertiesSubscriptions property.
        /// </summary>
        /// <returns>The list of subscriptions to the GetDataSourceProperties.</returns>
        public List<DataSourcePropertiesSub> GetDataSourcePropertiesSubscriptions()
        {
            return dataSourcePropertiesSubscriptions;
        }

        /// <summary>
        /// Get the dataSourcePropertyValueSubscriptions property.
        /// </summary>
        /// <returns>The list of subscriptions to the GetDataSourcePropertyValue.</returns>
        public List<DataSourcePropertyValueSub> GetDataSourcePropertyValueSubscriptions()
        {
            return dataSourcePropertyValueSubscriptions;
        }
    }

}