using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.DTM.Websocket;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk.collaboration;
using UnityEngine;
using UnityEngine.UIElements;
using WebSocketSharp.Server;

[ConnectorCreateField(typeof(WebSocketConnector))]
public class WebSocketConnectorInspector : ConnectorCreateFieldInspector
{
    private VisualElement fields;

    public WebSocketConnectorInspector()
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

            string domain = this.fields.Q<TextField>("FieldTwoInput")?.value;
            if (string.IsNullOrEmpty(domain))
            {
                error = "Path should not be Null nor Empty";
                return (false, null);
            }

            error = "Ok";
            return (true, new WebSocketConnectorInfo(domain, name));
        }

        error = "Visual Element should have been set";
        return (false, null);
    }

    public override VisualElement GetInspector()
    {
        if (this.fields == null)
            this.fields = Resources.Load<VisualTreeAsset>("ConnectorInspector/ConnectorCreatorInspectorWith2StringField").CloneTree();
        Label name = this.fields.Q<Label>("FieldOneName");
        name.text = "Name";
        name = this.fields.Q<Label>("FieldTwoName");
        name.text = "Domain";
        return this.fields;
    }
}

public class WebSocketConnectorInfo : IConnectorCreationInfo
{

    public WebSocketConnectorInfo()
    {
    }

    public WebSocketConnectorInfo(string domain, string name)
    {
        this.domain = domain;
        this.name = name;
    }

    public string domain = string.Empty;
    public string name = string.Empty;
}

[Connector("WebSocket Connector")]
public class WebSocketConnector : AbstractConnector, IIotConnector
{
    public override List<AbstractSubscription> subscriptions { get; set; }

    private HttpServer wssv;

    private readonly Dictionary<GenericThing, Dictionary<string, GenericTopic>> cache = new();
    private readonly Dictionary<string, GenericThing> things = new();

    private readonly Dictionary<string, List<Action<DataSource>>> thingWaitList = new();

    private string domain => (this.info as WebSocketConnectorInfo)?.domain;

    public override string GetName()
    {
        return (this.info as WebSocketConnectorInfo)?.name;
    }

    public WebSocketConnector(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
        this.subscriptions = new List<AbstractSubscription>();

        UMI3DCollaborationServer.Instance.OnServerStart.AddListener(() =>
        {

            TwinPlayer.Instance.ServerWebSocketPort = UMI3DCollaborationServer.FreeTcpPort(TwinPlayer.Instance.ServerWebSocketPort);
            this.wssv = new HttpServer(TwinPlayer.Instance.ServerWebSocketPort);

            this.wssv.AddWebSocketService(
                this.domain,
                () =>
                new WebSocketIOTConnection()
                {
                    iotConnector = this,
                    IgnoreExtensions = true,
                    Protocol = "echo-protocol"
                }
            );

            this.wssv.Start();

        });

        UMI3DCollaborationServer.Instance.OnServerStop.AddListener(() =>
        {

            this.wssv.RemoveWebSocketService(this.domain);
            this.wssv.Stop();
        });

    }

    internal void OnMessage(WebsocketTopic websocketTopic)
    {
        //Data conformity
        if (websocketTopic == null || websocketTopic.thingId == null || websocketTopic.topicId == null)
            return;

        //Reference Thing
        if (!this.things.ContainsKey(websocketTopic.thingId))
        {
            var th = websocketTopic.ToGenericThing();
            th.connector = this;
            this.things.Add(websocketTopic.thingId, th);

            OnThingAdded(th);
        }

        //Create Thing cache
        if (!this.cache.ContainsKey(this.things[websocketTopic.thingId]))
            this.cache.Add(this.things[websocketTopic.thingId], new Dictionary<string, GenericTopic>());

        Dictionary<string, GenericTopic> thingCache = this.cache[this.things[websocketTopic.thingId]];

        //Update topic cache...
        if (thingCache.ContainsKey(websocketTopic.topicId))
        {
            GenericTopic val = websocketTopic.MakeGeneric();
            thingCache[websocketTopic.topicId].LoadEntry(val);
        }
        // ...or create it
        else
        {
            GenericTopic to = websocketTopic.MakeGeneric();
            thingCache.Add(websocketTopic.topicId, to);
            this.things[websocketTopic.thingId].LoadEntry(to);
        }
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
        onSuccess.Invoke(this.things.Values.ToList());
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