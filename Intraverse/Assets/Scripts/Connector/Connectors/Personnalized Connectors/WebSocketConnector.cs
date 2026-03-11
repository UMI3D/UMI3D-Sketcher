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
            return (true, new WebSocketConnectorInfo(domain, name));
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

    private readonly Dictionary<GenericThing, Dictionary<string, GenericTopic>> cache = new Dictionary<GenericThing, Dictionary<string, GenericTopic>>();
    private readonly Dictionary<string, GenericThing> things = new Dictionary<string, GenericThing>();

    private readonly Dictionary<string, List<Action<DataSource>>> thingWaitList = new Dictionary<string, List<Action<DataSource>>>();

    private string domain => (info as WebSocketConnectorInfo)?.domain;

    public override string GetName()
    {
        return (info as WebSocketConnectorInfo)?.name;
    }

    public WebSocketConnector(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
        subscriptions = new List<AbstractSubscription>();

        UMI3DCollaborationServer.Instance.OnServerStart.AddListener(() =>
        {

            TwinPlayer.Instance.websocketPortUMI3D = UMI3DCollaborationServer.FreeTcpPort(TwinPlayer.Instance.websocketPortUMI3D);
            wssv = new HttpServer(TwinPlayer.Instance.websocketPortUMI3D);

            wssv.AddWebSocketService(
                this.domain,
                () =>
                new WebSocketIOTConnection()
                {
                    iotConnector = this,
                    IgnoreExtensions = true,
                    Protocol = "echo-protocol"
                }
            );

            wssv.Start();

        });

        UMI3DCollaborationServer.Instance.OnServerStop.AddListener(() =>
        {

            wssv.RemoveWebSocketService(this.domain);
            wssv.Stop();
        });



    }

    internal void OnMessage(WebsocketTopic websocketTopic)
    {
        //Data conformity
        if (websocketTopic == null || websocketTopic.thingId == null || websocketTopic.topicId == null)
            return;

        //Reference Thing
        if (!things.ContainsKey(websocketTopic.thingId))
        {
            var th = websocketTopic.ToGenericThing();
            th.connector = this;
            things.Add(websocketTopic.thingId, th);

            OnThingAdded(th);
        }

        //Create Thing cache
        if (!cache.ContainsKey(things[websocketTopic.thingId]))
            cache.Add(things[websocketTopic.thingId], new Dictionary<string, GenericTopic>());

        Dictionary<string, GenericTopic> thingCache = cache[things[websocketTopic.thingId]];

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
            things[websocketTopic.thingId].LoadEntry(to);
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
        onSuccess.Invoke(things.Values.ToList());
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
        if (!thingWaitList.ContainsKey(dataSourceName))
            thingWaitList.Add(dataSourceName, new List<Action<DataSource>>());

        thingWaitList[dataSourceName].Add(callback);
    }

    public void OnThingAdded(GenericThing th)
    {
        if (thingWaitList.ContainsKey(th.name))
        {
            foreach (Action<DataSource> callback in thingWaitList[th.name])
                callback.Invoke(th);

            thingWaitList.Remove(th.name);
        }
    }
}