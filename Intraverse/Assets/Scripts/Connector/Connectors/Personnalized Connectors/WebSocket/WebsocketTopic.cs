using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;

//namespace Gfi.DTM.Websocket
//{
[System.Serializable]
public class WebsocketTopic : JsonEntity
{
    private static readonly List<string> rangeUnits = new List<string> { "%" };
    public WebsocketTopic() : base() { }

    public string thingId;
    public string thingName;
    public string topicId;
    public string topicName;
    public string topicUnit;
    public object topicValue;

    public GenericTopic MakeGeneric()
    {
        var topic = new GenericTopic
        {
            Name = topicId,
            Description = "",
            Units = topicUnit,
            Value = (JSONObject)topicValue
        };

        switch (topicUnit)
        {
            case "STRING":
                topic.TopicType = new TString();
                break;
            case "BOOLEAN":
                topic.TopicType = new TBoolean();
                break;
            case "NUMBER":
                topic.TopicType = new TSingleFloat();
                break;
            case "VEC4":
                topic.TopicType = new TVector4();
                break;
            case "string":
                topic.TopicType = new TString();
                break;
            case "boolean":
                topic.TopicType = new TBoolean();
                break;
            case "number":
                topic.TopicType = new TSingleFloat();
                break;
            case "vec4":
                topic.TopicType = new TVector4();
                break;
            default:
                topic.TopicType = new Unknown();
                break;
        }

        return topic;
    }

    public GenericThing ToGenericThing()
    {
        var thing = new GenericThing
        {
            name = thingId
        };

        return thing;
    }
}
//}