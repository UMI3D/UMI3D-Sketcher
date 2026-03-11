using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;

[System.Serializable]
public class ThingworxTopic : JsonEntity
{
    private static readonly List<string> rangeUnits = new() { "%" };

    public string name;
    public string description;
    public string baseType;
    public int ordinal;
    public ThingworxTopicAspect aspects;

    public ThingworxTopic() { }

    /// <summary>
    /// Convert the ThingworsTopic to a GenericTopic.
    /// </summary>
    /// <returns>The GenericTopic.</returns>
    public GenericTopic MakeGeneric()
    {
        var topic = new GenericTopic
        {
            Name = this.name,
            Description = this.description,
            Units = this.aspects.units
        };

        switch (this.baseType)
        {
            case "STRING":
                topic.TopicType = new TString();
                break;
            case "BOOLEAN":
                topic.TopicType = new TBoolean();
                break;
            case "NUMBER":
                if (this.aspects != null && rangeUnits.Contains(this.aspects.units))
                    topic.TopicType = new TRangeFloat();
                else
                    topic.TopicType = new TSingleFloat();
                break;
            case "VEC4":
                topic.TopicType = new TVector4();
                break;
            default:
                topic.TopicType = new Unknown();
                break;
        }

        return topic;
    }
}

[System.Serializable]
public class ThingworxTopicAspect : JsonEntity
{
    public string dataChangeType;
    public float cacheTime = 0f;
    public string units = null;
    public bool isReadOnly = false;
    public bool isLogged = false;
    public string defaulValue = null;

    public ThingworxTopicAspect() { }
}