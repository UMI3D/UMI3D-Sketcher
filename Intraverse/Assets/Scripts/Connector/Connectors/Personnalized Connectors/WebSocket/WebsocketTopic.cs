using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;

//namespace Gfi.DTM.Websocket
//{
[System.Serializable]
public class WebsocketTopic : JsonEntity
{
    private static readonly List<string> rangeUnits = new() { "%" };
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
            Name = this.topicId,
            Description = "",
            Units = this.topicUnit,
            Value = (JSONObject)this.topicValue
        };

        topic.TopicType = this.topicUnit switch
        {
            "STRING" => new TString(),
            "BOOLEAN" => new TBoolean(),
            "NUMBER" => new TSingleFloat(),
            "VEC4" => new TVector4(),
            "string" => new TString(),
            "boolean" => new TBoolean(),
            "number" => new TSingleFloat(),
            "vec4" => new TVector4(),
            _ => new Unknown(),
        };
        return topic;
    }

    public GenericThing ToGenericThing()
    {
        var thing = new GenericThing
        {
            name = this.thingId
        };

        return thing;
    }
}
//}