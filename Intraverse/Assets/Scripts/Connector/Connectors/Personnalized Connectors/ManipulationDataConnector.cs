using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[ConnectorCreateField(typeof(ManipulationDataConnector))]
public class ManipulationDataInspector : ConnectorCreateFieldInspector
{
    private VisualElement fields;

    public ManipulationDataInspector()
    {
    }

    public override void Clear()
    {
        base.Clear();
        this.fields = null;
        GetInspector();
    }

    public override (bool, IConnectorCreationInfo) GetInfo(out string error)
    {
        if (this.fields != null)
        {
            string name = this.fields.Q<TextField>("FieldOneInput")?.value;
            if (string.IsNullOrEmpty(name))
            {
                error = "Path should not be Null nor Empty";
                return (false, null);
            }

            error = "Ok";
            return (true, new ManipulationDataConnectorInfo(name));
        }

        error = "Visual Element should have been set";
        return (false, null);
    }

    public override VisualElement GetInspector()
    {
        if (this.fields == null)
            this.fields = Resources.Load<VisualTreeAsset>("ConnectorInspector/ConnectorCreatorInspectorWith1StringField").CloneTree();
        Label name = this.fields.Q<Label>("FieldOneName");
        name.text = "Name";
        return this.fields;
    }
}

public class ManipulationDataConnectorInfo : IConnectorCreationInfo
{

    public ManipulationDataConnectorInfo()
    {
    }

    public ManipulationDataConnectorInfo(string name)
    {
        this.name = name;
    }

    public string name = string.Empty;
}

[Connector("Manipulation Data Connector", hideInCreationMenu: true, hideInLibrary: true)]
public class ManipulationDataConnector : AbstractConnector, IIotConnector
{
    public override List<AbstractSubscription> subscriptions { get; set; }

    private readonly List<GenericThing> things = new();

    private readonly Dictionary<string, List<Action<DataSource>>> thingWaitList = new();

    public ThingEvent onThingRemoved = new();

    public override string GetName()
    {
        return (this.info as ManipulationDataConnectorInfo)?.name;
    }

    public ManipulationDataConnector(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
        this.subscriptions = new List<AbstractSubscription>();
    }

    /// <summary>
    /// If possible, adds a new GenericThing.
    /// </summary>
    /// <param name="name">Name of the new GenericThing</param>
    public GenericThing CreateNewThing(string name)
    {
        if (ContainsThing(name))
        {
            PlayAPI.Log("Impossible to create a new GenericThing. There is already a thing named " + name + " .", DigitalTwinMaker.LOG_SEVERITY.Medium);
            return null;
        }
        else
        {
            var newThing = new GenericThing
            {
                name = name,
                connector = this
            };
            this.things.Add(newThing);
            return newThing;
        }
    }

    /// <summary>
    /// Deletes a thing.
    /// </summary>
    /// <param name="thing"></param>
    public void DeleteThing(GenericThing thing)
    {
        if (thing == null)
            return;

        if (ContainsThing(thing.name))
        {
            this.things.Remove(thing);
            this.onThingRemoved?.Invoke(thing);
            TwinPlayer.Instance?.RemoveDataSource(thing);
        }
    }

    /// <summary>
    /// If it is possible, rename a Generic Thing.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="newName"></param>
    public void RenameThing(string name, string newName)
    {
        bool isNameUnique = this.things.Find(t => t.name == newName) == null;

        if (!isNameUnique)
        {
            PlayAPI.Log("There is already a GenericThing named " + newName, DigitalTwinMaker.LOG_SEVERITY.Medium);
            return;
        }

        GenericThing thingToRename = this.things.Find(t => t.name == name);
        if (thingToRename != null)
        {
            thingToRename.name = newName;
        }
        else
        {
            PlayAPI.Log("Try to rename " + name + " GenericThing but it does not exist", DigitalTwinMaker.LOG_SEVERITY.Medium);
        }
    }

    /// <summary>
    /// Check if a Generic thing exists or not.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public bool ContainsThing(string name)
    {
        return this.things.Find(t => t.name == name) != null;
    }

    public GenericThing GetThing(string name)
    {
        return this.things.Find(t => t.name == name);
    }

    public GenericThing GetThing(int id)
    {
        return this.things.Find(t => t.id == id);
    }

    /// <summary>
    /// Adds or modifty a topic, if the Generic Thing exists.
    /// </summary>
    /// <param name="thingName"></param>
    /// <param name="topicName"></param>
    /// <param name="value"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public GenericTopic AddOrModifyTopic(string thingName, string topicName, JSONObject value, AbstractTopicType type)
    {
        if (ContainsThing(thingName))
        {
            GenericThing thing = this.things.Find(th => th.name == thingName);

            var topic = new GenericTopic
            {
                Description = "",
                MetaData = null,
                Name = topicName,
                TopicType = type,
                Units = "",
                Value = value
            };

            if (thing.GetEntry(topicName) is not GenericTopic t)
            {
                thing.LoadEntry(topic);
                t = topic;
            }
            else
                t.LoadEntry(topic, true);

            return t;
        }
        else
        {
            return null;
        }
    }

    public IEnumerator GetDataSources(Action<List<DataSource>> onSuccess, Action<WebRequestError> onError)
    {
        var dataSources = new List<DataSource>();
        this.things.ForEach(t => dataSources.Add(t));
        onSuccess?.Invoke(dataSources);
        yield break;
    }

    public IEnumerator GetDataSourceProperties(DataSource dataSource, Action onSuccess, Action<WebRequestError> onError)
    {
        return null;
    }

    public IEnumerator GetDataSourcePropertyValue(DataSource dataSource, DataEntry dataEntry, Action onSuccess, Action<WebRequestError> onError)
    {
        return null;
    }

    public IEnumerator GetThings(Action<List<GenericThing>> onSuccess, Action<WebRequestError> onError)
    {
        onSuccess.Invoke(new List<GenericThing>(this.things));

        yield return null;
    }

    public IEnumerator GetThingProperties(GenericThing thing, Action onSuccess, Action<WebRequestError> onError)
    {
        onSuccess.Invoke();

        yield return null;
    }

    public IEnumerator GetThingPropertyValue(GenericThing thing, GenericTopic topic, Action onSuccess, Action<WebRequestError> onError)
    {
        onSuccess.Invoke();

        yield return null;
    }

    public override void OnSubscription(AbstractSubscription subscription)
    {
        var sub = (IotSubscription)subscription;

        if (sub != null)
        {
            if (sub.GetSubscribedToGetThings())
                ConnectorManager.StartCoroutine(SubGetThings(sub));
            if (sub.GetThingPropertiesSubscriptions().Count > 0)
                foreach (ThingPropertiesSub ssub in sub.GetThingPropertiesSubscriptions())
                    ConnectorManager.StartCoroutine(SubGetThingProperties(sub, ssub));
            if (sub.GetThingPropertyValueSubscriptions().Count > 0)
                foreach (ThingPropertyValueSub ssub in sub.GetThingPropertyValueSubscriptions())
                    ConnectorManager.StartCoroutine(SubGetThingPropertyValue(sub, ssub));
        }
    }

    /// <summary>
    /// Coroutine for the GetThings subscription.
    /// </summary>
    /// <param name="subscription">The subscription to the GetThings function.</param>
    private IEnumerator SubGetThings(IotSubscription subscription)
    {
        float t = Time.time;
        while (this.subscriptions.Contains(subscription))
        {
            yield return GetThings(subscription.GetThingsCallback(), subscription.GetThingsErrorCallback());

            t = Time.time - t;

            yield return new WaitForSeconds(Mathf.Max(0f, subscription.GetIntervalBetweenGetThings() - t));

            t = Time.time;
        }
    }

    /// <summary>
    /// Coroutine for the GetThingProperties subscription.
    /// </summary>
    /// <param name="subscription">The subscription the the GetThingProperties function.</param>
    /// <param name="sub">The information about the specific subscription.</param>
    /// <returns></returns>
    private IEnumerator SubGetThingProperties(IotSubscription subscription, ThingPropertiesSub sub)
    {
        float t = Time.time;
        while ((subscription != null) && this.subscriptions.Contains(subscription))
        {
            yield return GetThingProperties(sub.thing, sub.getThingPropertiesCallback, sub.getThingPropertiesErrorCallback);

            t = Time.time - t;

            yield return new WaitForSeconds(Mathf.Max(0f, sub.intervalBetweenGetThingProperties - t));

            t = Time.time;
        }
    }

    /// <summary>
    /// Coroutine for the GetThingPropertyValue subscription.
    /// </summary>
    /// <param name="subscription">The subscription the the GetThingPropertyValue function.</param>
    /// <param name="sub">The information about the specific subscription.</param>
    /// <returns></returns>
    private IEnumerator SubGetThingPropertyValue(IotSubscription subscription, ThingPropertyValueSub sub)
    {
        float t = Time.time;
        while ((subscription != null) && this.subscriptions.Contains(subscription))
        {
            yield return GetThingPropertyValue(sub.thing, sub.topic, sub.getThingPropertyValueCallback, sub.getThingPropertyValueErrorCallback);

            t = Time.time - t;

            yield return new WaitForSeconds(Mathf.Max(0f, sub.intervalBetweenGetThingPropertyValue - t));

            t = Time.time;
        }
    }

    public override void OnUnsubscription(AbstractSubscription subscription)
    {

    }

    public IEnumerator PostDataSourceInteraction(DataSource dataSource, DataEntry dataEntry, string action)
    {
        return null;
    }

    public IEnumerator PostThingInteraction(GenericThing thing, GenericTopic topic, string action)
    {
        yield return null;
    }

    public void WaitForDataSource(string dataSourceName, Action<DataSource> callback)
    {
        if (!this.thingWaitList.ContainsKey(dataSourceName))
            this.thingWaitList.Add(dataSourceName, new List<Action<DataSource>>());

        this.thingWaitList[dataSourceName].Add(callback);
    }

    public void OnThingAdded(GenericThing th)
    {
        if (this.thingWaitList.ContainsKey(th.name))
        {
            foreach (Action<DataSource> callback in this.thingWaitList[th.name])
                callback.Invoke(th);

            this.thingWaitList.Remove(th.name);
        }
    }
}
