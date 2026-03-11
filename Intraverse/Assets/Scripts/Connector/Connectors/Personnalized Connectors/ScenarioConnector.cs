using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

[ConnectorCreateField(typeof(ScenarioConnector))]
public class ScenarioConnectorInspector : ConnectorCreateFieldInspector
{
    private VisualElement fields;

    public ScenarioConnectorInspector()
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
            return (true, new ScenarioConnectorInfo(name));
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

public class ScenarioConnectorInfo : IConnectorCreationInfo
{

    public ScenarioConnectorInfo()
    {
    }

    public ScenarioConnectorInfo(string name)
    {
        this.name = name;
    }
    public string name = string.Empty;
}

[Connector("Scenario Connector", hideInCreationMenu: true, hideInLibrary: true)]
public class ScenarioConnector : AbstractConnector, IIotConnector
{
    public override List<AbstractSubscription> subscriptions { get; set; }

    private readonly GenericThing scenario = null;

    private readonly Dictionary<string, List<Action<DataSource>>> thingWaitList = new();

    public override string GetName()
    {
        return (this.info as ScenarioConnectorInfo)?.name;
    }

    public ScenarioConnector(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
        this.subscriptions = new List<AbstractSubscription>();

        this.scenario = new GenericThing
        {
            name = "Scenario",
            connector = this
        };

        OnThingAdded(this.scenario);
    }

    public GenericThing GetScenario()
    {
        return this.scenario;
    }

    public void RenameTopic(string name, string newName)
    {
        this.scenario.RenameEntry(name, newName);
    }

    public bool ContainsTopic(string name)
    {
        return this.scenario.GetEntry(name) != null;
    }

    public GenericTopic AddOrModifyTopic(string name, JSONObject value, AbstractTopicType type)
    {
        var topic = new GenericTopic
        {
            Description = "",
            MetaData = null,
            Name = name,
            TopicType = type,
            Units = "",
            Value = value
        };

        if (this.scenario.GetEntry(name) is not GenericTopic t)
        {
            this.scenario.LoadEntry(topic);
            t = topic;
        }
        else
            t.LoadEntry(topic, true);

        return t;
    }

    public void RemoveTopic(string name)
    {
        this.scenario.RemoveEntry(name);
    }

    public IEnumerator GetDataSources(Action<List<DataSource>> onSuccess, Action<WebRequestError> onError)
    {
        if (this.scenario != null)
            onSuccess?.Invoke(new List<DataSource> { this.scenario });
        else
            onError?.Invoke(WebRequestError.FailedToAnalyze);

        yield break;
    }

    public IEnumerator GetDataSourceProperties(DataSource dataSource, Action onSuccess, Action<WebRequestError> onError)
    {
        if (dataSource != null && dataSource == this.scenario)
            onSuccess?.Invoke();
        else
            onError?.Invoke(WebRequestError.FailedToAnalyze);

        yield break;
    }

    public IEnumerator GetDataSourcePropertyValue(DataSource dataSource, DataEntry dataEntry, Action onSuccess, Action<WebRequestError> onError)
    {
        if (dataSource != null && dataSource == this.scenario && dataSource.entries != null && dataSource.GetEntries().Contains(dataEntry))
            onSuccess?.Invoke();
        else
            onError?.Invoke(WebRequestError.FailedToAnalyze);

        yield break;
    }

    public IEnumerator GetThings(Action<List<GenericThing>> onSuccess, Action<WebRequestError> onError)
    {
        if (this.scenario != null)
            onSuccess?.Invoke(new List<GenericThing> { this.scenario });
        else
            onError?.Invoke(WebRequestError.FailedToAnalyze);

        yield break;
    }

    public IEnumerator GetThingProperties(GenericThing thing, Action onSuccess, Action<WebRequestError> onError)
    {
        if (thing != null && thing == this.scenario)
            onSuccess?.Invoke();
        else
            onError?.Invoke(WebRequestError.FailedToAnalyze);

        yield break;
    }

    public IEnumerator GetThingPropertyValue(GenericThing thing, GenericTopic topic, Action onSuccess, Action<WebRequestError> onError)
    {
        if (thing != null && thing == this.scenario && thing.entries != null && thing.GetEntries().Contains(topic))
            onSuccess?.Invoke();
        else
            onError?.Invoke(WebRequestError.FailedToAnalyze);

        yield break;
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