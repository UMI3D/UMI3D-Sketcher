using DigitalTwinMaker.Scene;
using System;
using System.Collections.Generic;



namespace DigitalTwinMaker.Connector
{

    public struct ThingPropertiesSub
    {
        public GenericThing thing;
        public float intervalBetweenGetThingProperties;
        public Action getThingPropertiesCallback;
        public Action<WebRequestError> getThingPropertiesErrorCallback;

        public ThingPropertiesSub(GenericThing thing, float intervalBetweenGetThingProperties,
            Action getThingPropertiesCallback, Action<WebRequestError> getThingPropertiesErrorCallback)
        {
            this.thing = thing;
            this.intervalBetweenGetThingProperties = intervalBetweenGetThingProperties;
            this.getThingPropertiesCallback = getThingPropertiesCallback;
            this.getThingPropertiesErrorCallback = getThingPropertiesErrorCallback;
        }
    }

    public struct ThingPropertyValueSub
    {
        public GenericThing thing;
        public GenericTopic topic;
        public float intervalBetweenGetThingPropertyValue;
        public Action getThingPropertyValueCallback;
        public Action<WebRequestError> getThingPropertyValueErrorCallback;

        public ThingPropertyValueSub(GenericThing thing, GenericTopic topic, float intervalBetweenGetThingPropertyValue,
            Action getThingPropertyValueCallback, Action<WebRequestError> getThingPropertyValueErrorCallback)
        {
            this.thing = thing;
            this.topic = topic;
            this.intervalBetweenGetThingPropertyValue = intervalBetweenGetThingPropertyValue;
            this.getThingPropertyValueCallback = getThingPropertyValueCallback;
            this.getThingPropertyValueErrorCallback = getThingPropertyValueErrorCallback;
        }
    }

    public class IotSubscription : DataSourceSubscription
    {
        protected bool subscribedToGetThings;
        protected float intervalBetweenGetThings;
        protected Action<List<GenericThing>> thingsCallback;
        protected Action<WebRequestError> thingsErrorCallback;

        protected List<ThingPropertiesSub> thingPropertiesSubscriptions = new List<ThingPropertiesSub>();
        protected List<ThingPropertyValueSub> thingPropertyValueSubscriptions = new List<ThingPropertyValueSub>();

        public IotSubscription(IConnector connector,
            bool subscriptionToGetThings, float intervalBetweenGetThings,
            Action<List<GenericThing>> getThingsCallback, Action<WebRequestError> getThingsErrorCallback,
            bool subscriptionToGetDataSources, float intervalBetweenGetDataSources,
            Action<List<DataSource>> getDataSourcesCallback, Action<WebRequestError> getDataSourcesErrorCallback)
            : base(connector, subscriptionToGetDataSources, intervalBetweenGetDataSources, getDataSourcesCallback, getDataSourcesErrorCallback)
        {
            this.subscribedToGetThings = subscriptionToGetThings;

            this.intervalBetweenGetThings = intervalBetweenGetThings;

            this.thingsCallback = getThingsCallback;

            this.thingsErrorCallback = getThingsErrorCallback;
        }

        /// <summary>
        /// Add a subscription to the GetThingProperties of a GenericThing.
        /// </summary>
        /// <param name="thing">The GenericThing to subscribe to.</param>
        /// <param name="intervalBetweenGetThingProperties">The interval in seconds between each GetThingProperties.</param>
        /// <param name="getThingPropertiesCallback">The callback to use when successing at getting the new GenericThing properties.</param>
        /// <param name="getThingPropertiesErrorCallback">The callback to use when an error occur when getting the new GenericThing properties.</param>
        public void AddGetThingProperties(GenericThing thing, float intervalBetweenGetThingProperties, Action getThingPropertiesCallback, Action<WebRequestError> getThingPropertiesErrorCallback)
        {
            var sub = new ThingPropertiesSub(thing, intervalBetweenGetThingProperties, getThingPropertiesCallback, getThingPropertiesErrorCallback);
            thingPropertiesSubscriptions.Add(sub);
        }

        /// <summary>
        /// Add a subscription to the GetThingPropertyValue of a GenericTopic in a GenericThing.
        /// </summary>
        /// <param name="thing">The GenericThing to subscribe to.</param>
        /// <param name="topic">The GenericTopic to subscribe to.</param>
        /// <param name="intervalBetweenGetThingPropertyValue">The interval in seconds between each GetThingPropertyValue.</param>
        /// <param name="getThingPropertyValueCallback">The callback to use when successing at getting the new GenericThing property value.</param>
        /// <param name="getThingPropertyValueErrorCallback">The callback to use when an error occur when getting the new GenericThing property value.</param>
        public void AddGetThingPropertyValue(GenericThing thing, GenericTopic topic, float intervalBetweenGetThingProperty, Action getThingPropertyValueCallback, Action<WebRequestError> getThingPropertyValueErrorCallback)
        {
            var sub = new ThingPropertyValueSub(thing, topic, intervalBetweenGetThingProperty, getThingPropertyValueCallback, getThingPropertyValueErrorCallback);
            thingPropertyValueSubscriptions.Add(sub);
        }

        /// <summary>
        /// Get the subscribedToGetThings property.
        /// </summary>
        /// <returns>If it is subscribed to GetThings.</returns>
        public bool GetSubscribedToGetThings()
        {
            return subscribedToGetThings;
        }

        /// <summary>
        /// Get the intervalBetweenGetThings property.
        /// </summary>
        /// <returns>The interval in seconds between GetThings calls.</returns>
        public float GetIntervalBetweenGetThings()
        {
            return intervalBetweenGetThings;
        }

        /// <summary>
        /// Get the thingsCallback property.
        /// </summary>
        /// <returns>The callback to call in GetThings.</returns>
        public Action<List<GenericThing>> GetThingsCallback()
        {
            return thingsCallback;
        }

        /// <summary>
        /// Get the thingsErrorCallback property.
        /// </summary>
        /// <returns>The callback to call if an error occurs in GetThings.</returns>
        public Action<WebRequestError> GetThingsErrorCallback()
        {
            return thingsErrorCallback;
        }

        /// <summary>
        /// Get the thingPropertiesSubscriptions property.
        /// </summary>
        /// <returns>The list of subscriptions to the GetThingProperties.</returns>
        public List<ThingPropertiesSub> GetThingPropertiesSubscriptions()
        {
            return thingPropertiesSubscriptions;
        }

        /// <summary>
        /// Get the thingPropertyValueSubscriptions property.
        /// </summary>
        /// <returns>The list of subscriptions to the GetThingPropertyValue.</returns>
        public List<ThingPropertyValueSub> GetThingPropertyValueSubscriptions()
        {
            return thingPropertyValueSubscriptions;
        }

    }
}