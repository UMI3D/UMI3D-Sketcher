using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;

[ConnectorCreateField(typeof(ThingworxConnector))]
public class ThingworxConnectorInspector : ConnectorCreateFieldInspector
{
    private VisualElement fields;

    public ThingworxConnectorInspector()
    {
    }

    public override void Clear()
    {
        base.Clear();
        fields = null;
        GetInspector();
    }

    public override (bool, IConnectorCreationInfo) GetInfo(out string error)
    {
        if (fields != null)
        {
            string name = fields.Q<TextField>("FieldOneInput")?.value;
            if (string.IsNullOrEmpty(name))
            {
                error = "Path should not be Null nor Empty";
                return (false, null);
            }
            string domain = fields.Q<TextField>("FieldTwoInput")?.value;
            if (string.IsNullOrEmpty(domain))
            {
                error = "Path should not be Null nor Empty";
                return (false, null);
            }
            error = "Ok";
            return (true, new ThingworxConnectorInfo(domain, name));
        }

        error = "Visual Element should have been set";
        return (false, null);
    }

    public override VisualElement GetInspector()
    {
        if (fields == null)
            fields = Resources.Load<VisualTreeAsset>("ConnectorInspector/ConnectorCreatorInspectorWith2StringField").CloneTree();
        Label name = fields.Q<Label>("FieldOneName");
        name.text = "Name";
        name = fields.Q<Label>("FieldTwoName");
        name.text = "Domain";
        return fields;
    }
}

public class ThingworxConnectorInfo : IConnectorCreationInfo
{
    public ThingworxConnectorInfo()
    {
    }

    public ThingworxConnectorInfo(string domain, string name)
    {
        this.domain = domain;
        this.name = name;
    }

    public string domain = string.Empty;
    public string name = string.Empty;
}

[Connector("Thingworx Connector")]
public class ThingworxConnector : AbstractConnector, IIotConnector
{
    public override List<AbstractSubscription> subscriptions { get; set; }

    public Dictionary<string, GenericThing> cache = new Dictionary<string, GenericThing>();

    public string domain => (info as ThingworxConnectorInfo)?.domain;
    public override string GetName()
    {
        return (info as ThingworxConnectorInfo)?.name;
    }

    public ThingworxConnector(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
        subscriptions = new List<AbstractSubscription>();
    }

    public IEnumerator GetDataSources(Action<List<DataSource>> onSuccess, Action<WebRequestError> onError)
    {
        return null;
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
        string result = null;
        bool error = false;

        yield return WebRequestHandler.RequestFor(domain, "Things/", new LoginPasswordConnectionBehaviour(true), (string s) => { result = s; }, (WebRequestError e) => { error = true; onError(e); });

        if (!error && result != null)
        {
            bool deserializeOK = false;

            var deserialize = new Thread(() =>
            {
                var jobj = new JSONObject(result);
                JSONObject rows = jobj.GetField("rows");
                deserializeOK = true;
                foreach (JSONObject j in rows.list)
                {
                    if (!cache.ContainsKey(j.GetField("name").str))
                    {
                        var thing = new GenericThing
                        {
                            connector = this,
                            name = j.GetField("name").str
                        };
                        cache.Add(thing.name, thing);
                    }
                }
            });
            deserialize.Start();
            yield return new WaitWhileThreadRunning(deserialize);
            if (!deserializeOK)
            {
                if (onError != null)
                    onError.Invoke(WebRequestError.FailedToAnalyze);
            }
            else
                onSuccess.Invoke(cache.Values.ToList());
        }
    }

    public IEnumerator GetThingProperties(GenericThing thing, Action onSuccess, Action<WebRequestError> onError)
    {
        string result = null;
        bool error = false;

        yield return WebRequestHandler.RequestFor(domain, "Things/" + thing.name + "/Properties/", new LoginPasswordConnectionBehaviour(true), (string s) => { result = s; }, (WebRequestError e) => { error = true; onError(e); });

        if (!error && result != null)
        {
            List<DataEntry> list = null;
            var deserialize = new Thread(() =>
            {
                var jobj = new JSONObject(result);
                list = JsonToTopics(jobj);
            });
            deserialize.Start();
            yield return new WaitWhileThreadRunning(deserialize);
            if (list == null)
            {
                if (onError != null)
                    onError.Invoke(WebRequestError.FailedToAnalyze);
            }
            else
            {
                thing.LoadEntries(list);
                onSuccess.Invoke();
            }
        }
    }

    /// <summary>
    /// Deserialize the list of GenericTopic in a JSONObject.
    /// </summary>
    /// <param name="json">The JSONObject to deserialize.</param>
    /// <returns>The List of GenericTopic deserialized from the JSONObject.</returns>
    public List<DataEntry> JsonToTopics(JSONObject json)
    {
        var results = new List<DataEntry>();
        JSONObject dataShape = json.GetField("dataShape");
        JSONObject rows = json.GetField("rows").list[0];
        JSONObject fieldDefinitions = dataShape.GetField("fieldDefinitions");
        List<string> fields = fieldDefinitions.keys;
        foreach (string field in fields)
        {
            var ttopic = Gfi.Utils.Json.JsonUtility.Deserialize(fieldDefinitions.GetField(field), typeof(ThingworxTopic)) as ThingworxTopic;
            GenericTopic topic = ttopic.MakeGeneric();
            topic.Value = rows.GetField(ttopic.name);
            results.Add(topic);
        }

        return results;
    }

    public IEnumerator GetThingPropertyValue(GenericThing thing, GenericTopic topic, Action onSuccess, Action<WebRequestError> onError)
    {
        string result = null;
        bool error = false;

        yield return WebRequestHandler.RequestFor(domain, "Things/" + thing.name + "/Properties/" + topic.Name, new LoginPasswordConnectionBehaviour(true), (string s) => { result = s; }, (WebRequestError e) => { error = true; onError(e); });

        if (!error && result != null)
        {
            DataEntry tpc = JsonToTopics(new JSONObject(result)).First();
            if (topic == null)
                onError.Invoke(WebRequestError.FailedToAnalyze);
            else
            {
                topic.LoadEntry(tpc);

                onSuccess.Invoke();
            }
        }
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
        while (subscriptions.Contains(subscription))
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
        while ((subscription != null) && (subscriptions.Contains(subscription)))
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
        while ((subscription != null) && (subscriptions.Contains(subscription)))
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
        DigitalTwinMaker.Console.Log("DataSource <b>" + dataSourceName + "</b> might have been removed from Thingworx. Verify in Thingworx.", LOG_SEVERITY.Medium);
    }
}

internal class WaitWhileThreadRunning : CustomYieldInstruction
{
    private readonly Thread thread;

    public override bool keepWaiting => thread.IsAlive;

    public WaitWhileThreadRunning(Thread thread) { this.thread = thread; }
}