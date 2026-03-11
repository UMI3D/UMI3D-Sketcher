using Intraverse.Common.Logging;
using Intraverse.Common.Serialization;
using Intraverse.Common.Services;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Model;
using Newtonsoft.Json;
using System;
using System.Globalization;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Common.Serializer
{
    public class GraphEntitySerializerModule : ObjectSerializerModule
    {
        private readonly CultureInfo culture = CultureInfo.InvariantCulture;

        private readonly IGenericLogger logger;

        private readonly IEventController eventManager;

        private readonly IFilesService filesService;

        public GraphEntitySerializerModule(IGenericLogger logger, IEventController eventManager, IFilesService filesService)
        {
            this.logger = logger;
            this.eventManager = eventManager;
            this.filesService = filesService;
        }

        public override bool CanHandle(Type type)
        {
            switch (type)
            {
                case Type _ when type == typeof((ulong, ulong)):
                case Type _ when type == typeof(GraphFunction):
                case Type _ when type == typeof(GraphVariable):
                case Type _ when type == typeof(TriggerType):
                case Type _ when typeof(IntraverseEvent).IsAssignableFrom(type):
                case Type _ when typeof(Graph).IsAssignableFrom(type):
                case Type _ when typeof(RemoteGraphDescription).IsAssignableFrom(type):
                case Type _ when typeof(IFile).IsAssignableFrom(type):
                    return true;
                default:
                    break;
            }

            return false;
        }

        public override object Deserialize(Type type, string serializedData)
        {
            switch (type)
            {
                case Type _ when type == typeof(GraphFunction):
                case Type _ when type == typeof((ulong, ulong)):
                case Type _ when type == typeof(GraphVariable):
                    if (string.IsNullOrEmpty(serializedData))
                        return null;

                    try
                    {
                        string[] data = serializedData.Split(";");
                        if (data.Length == 2)
                        {
                            if (ulong.TryParse(data[0], NumberStyles.Integer, this.culture, out ulong item1) &&
                                ulong.TryParse(data[1], NumberStyles.Integer, this.culture, out ulong item2))
                            {
                                (ulong item1, ulong item2) res = (item1, item2);
                                return res.item1 == 0 && res.item2 == 0 ? null : res;
                            }
                            else
                            {
                                throw new InvalidCastException();
                            }
                        }
                        else
                        {
                            throw new InvalidCastException();
                        }
                    }
                    catch
                    {
                        this.logger.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    return null;

                case Type _ when typeof(Graph).IsAssignableFrom(type):
                    if (string.IsNullOrEmpty(serializedData))
                        return null;

                    try
                    {
                        return ulong.TryParse(serializedData, out ulong evId) ? evId : throw new NotImplementedException();
                    }
                    catch
                    {
                        this.logger.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;

                case Type _ when typeof(IntraverseEvent).IsAssignableFrom(type):

                    if (string.IsNullOrEmpty(serializedData))
                        return null;

                    try
                    {
                        if (ulong.TryParse(serializedData, out ulong evId))
                        {
                            return this.eventManager.GetEvent(evId);
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                    }
                    catch
                    {
                        this.logger.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;
                case Type _ when type == typeof(TriggerType):
                    break;

                case Type when typeof(RemoteGraphDescription).IsAssignableFrom(type):

                    if (string.IsNullOrEmpty(serializedData))
                        return null;

                    try
                    {
                        RemoteGraphDescription data = JsonConvert.DeserializeObject<RemoteGraphDescription>(serializedData);
                        return data;
                    }
                    catch
                    {
                        this.logger.LogError("Impossible to deserialize RemoteGraphDescription " + serializedData);
                    }

                    break;

                case Type _ when type == typeof(IFile):
                    if (string.IsNullOrEmpty(serializedData))
                        return null;

                    try
                    {
                        return this.filesService.GetFile(serializedData);
                    }
                    catch
                    {
                        this.logger.LogError("Impossible to deserialize IFile " + serializedData);
                    }

                    break;
                default:
                    break;
            }

            return null;
        }

        public override void Serialize(object obj, out string serializedValue)
        {
            serializedValue = obj switch
            {
                (ulong id, ulong otherId) => id.ToString() + ";" + otherId.ToString(),
                IntraverseEvent ev => ev.Id?.ToString(),
                Graph graph => graph.Id.ToString(),
                RemoteGraphDescription description => JsonConvert.SerializeObject(description),
                _ => string.Empty,
            };
            return;
        }
    }

    [Serializable]
    public struct SerializableVector2
    {
        public float x;

        public float y;

        public static implicit operator SerializableVector2(Vector2 v)
        {
            return new SerializableVector2 { x = v.x, y = v.y };
        }

        public static implicit operator Vector2(SerializableVector2 v)
        {
            return new Vector2(v.x, v.y);
        }
    }

    [Serializable]
    public struct SerializableColor
    {
        public float r;

        public float g;

        public float b;

        public float a;

        public static implicit operator SerializableColor(Color v)
        {
            return new SerializableColor { r = v.r, g = v.g, b = v.b, a = v.a };
        }

        public static implicit operator Color(SerializableColor v)
        {
            return new Color(v.r, v.g, v.b, v.a);
        }
    }
}
