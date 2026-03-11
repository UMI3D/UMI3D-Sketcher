using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Intraverse.GraphEditor.Common.Serializer
{
    public class BaseGraphObjectSerializerModule : GraphObjectSerializerModule
    {
        readonly CultureInfo culture = CultureInfo.InvariantCulture;

        public override bool CanHandle(Type type)
        {
            switch (type)
            {
                case Type _ when type == typeof(string):
                case Type _ when type == typeof(int):
                case Type _ when type == typeof(ulong):
                case Type _ when type == typeof(uint):
                case Type _ when type == typeof(float):
                case Type _ when type == typeof(bool):
                case Type _ when type == typeof(Vector2):
                case Type _ when type == typeof(Vector3):
                case Type _ when type == typeof(Vector4):
                case Type _ when type == typeof(Quaternion):
                case Type _ when type == typeof(Color):
                case Type _ when type == typeof((ulong, ulong)):
                case Type _ when type == typeof(GraphVariable):
                case Type _ when type == typeof(TriggerType):
                case Type _ when typeof(Graph).IsAssignableFrom(type):
                case Type _ when typeof(IntraverseEvent).IsAssignableFrom(type):
                    return true;
                default:
                    break;
            }

            return false;
        }

        public override string Serialize(object value)
        {
            if (value is null)
                return string.Empty;

            string res = string.Empty;

            switch (value)
            {
                case string:
                case int:
                case uint:
                case ulong:
                case bool:
                    res = value.ToString();
                    break;
                case float f:
                    res = f.ToString("F3", this.culture);
                    break;
                case Vector2 vec2:
                    res = vec2.x.ToString(this.culture) + ";" + vec2.y.ToString(this.culture);
                    break;
                case Vector3 vec3:
                    res = vec3.x.ToString(this.culture) + ";" + vec3.y.ToString(this.culture) + ";" + vec3.z.ToString(this.culture);
                    break;
                case Vector4 vec4:
                    res = vec4.x.ToString(this.culture) + ";" + vec4.y.ToString(this.culture) + ";" + vec4.z.ToString(this.culture) + ";" + vec4.w.ToString(this.culture);
                    break;
                case Quaternion q:
                    res = q.x.ToString(this.culture) + ";" + q.y.ToString(this.culture) + ";" + q.z.ToString(this.culture) + ";" + q.w.ToString(this.culture);
                    break;
                case Color c:
                    res = c.r.ToString(this.culture) + ";" + c.g.ToString(this.culture) + ";" + c.b.ToString(this.culture) + ";" + c.a.ToString(this.culture);
                    break;
                case (ulong id, ulong otherId):
                    res = id.ToString() + ";" + otherId.ToString();
                    break;
                case IntraverseEvent ev:
                    res = ev.Id?.ToString();
                    break;
                default:
                    break;
            }

            return res;
        }

        public override object Deserialize(Type type, string serializedData)
        {
            switch (type)
            {
                case Type _ when type == typeof(string):
                    return serializedData;
                case Type _ when type == typeof(int):

                    if (!string.IsNullOrEmpty(serializedData))
                        serializedData = serializedData.Split(",").FirstOrDefault().Split(".").FirstOrDefault();

                    if (int.TryParse(serializedData, out int result))
                        return result;

                    break;
                case Type _ when type == typeof(uint):
                    if (!string.IsNullOrEmpty(serializedData))
                        serializedData = serializedData.Split(",").FirstOrDefault().Split(".").FirstOrDefault();

                    if (uint.TryParse(serializedData, out uint r))
                        return r;

                    break;
                case Type _ when type == typeof(ulong):

                    if (ulong.TryParse(serializedData, out ulong ul))
                        return ul;

                    break;
                case Type _ when type == typeof(float):

                    if (float.TryParse(serializedData, NumberStyles.Number, this.culture, out float f))
                        return f;

                    break;
                case Type _ when type == typeof(bool):

                    if (bool.TryParse(serializedData, out bool b))
                        return b;

                    break;
                case Type _ when type == typeof(Vector2):

                    if (string.IsNullOrEmpty(serializedData))
                        return Vector2.zero;

                    try
                    {
                        string[] data = serializedData.Split(";");
                        return new Vector2(float.Parse(data[0], this.culture), float.Parse(data[1], this.culture));
                    }
                    catch
                    {
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;
                case Type _ when type == typeof(Vector3):

                    if (string.IsNullOrEmpty(serializedData))
                        return Vector3.zero;

                    try
                    {
                        string[] data = serializedData.Split(";");
                        return new Vector3(float.Parse(data[0], this.culture), float.Parse(data[1], this.culture), float.Parse(data[2], this.culture));
                    }
                    catch
                    {

                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;
                case Type _ when type == typeof(Vector4):

                    if (string.IsNullOrEmpty(serializedData))
                        return Vector4.zero;

                    try
                    {
                        string[] data = serializedData.Split(";");
                        return new Vector4(float.Parse(data[0], this.culture), float.Parse(data[1], this.culture), float.Parse(data[2], this.culture), float.Parse(data[3], this.culture));
                    }
                    catch
                    {
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;

                case Type _ when type == typeof(Quaternion):

                    if (string.IsNullOrEmpty(serializedData))
                        return Quaternion.identity;

                    try
                    {
                        string[] data = serializedData.Split(";");
                        return new Quaternion(float.Parse(data[0], this.culture), float.Parse(data[1], this.culture), float.Parse(data[2], this.culture), float.Parse(data[3], this.culture));
                    }
                    catch
                    {
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;

                case Type _ when type == typeof(Color):

                    try
                    {
                        string[] data = serializedData.Split(";");
                        return new Color(float.Parse(data[0], this.culture), float.Parse(data[1], this.culture), float.Parse(data[2], this.culture), float.Parse(data[3], this.culture));
                    }
                    catch
                    {
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;

                case Type _ when type == typeof((ulong, ulong)):
                case Type _ when type == typeof(GraphVariable):
                    try
                    {
                        string[] data = serializedData.Split(";");
                        if (data.Length == 2)
                        {
                            return (ulong.Parse(data[0], this.culture), ulong.Parse(data[1], this.culture));
                        }
                    }
                    catch
                    {
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;
                case Type _ when typeof(Graph).IsAssignableFrom(type):
                    if (string.IsNullOrEmpty(serializedData))
                        return null;

                    try
                    {
                        return ulong.TryParse(serializedData, out ulong evId) ? evId : throw new NotImplementedException();
                    }
                    catch
                    {
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;
                case Type _ when type == typeof(IntraverseEvent) || type.IsSubclassOf(typeof(IntraverseEvent)):

                    if (string.IsNullOrEmpty(serializedData))
                        return null;

                    try
                    {
                        return ulong.TryParse(serializedData, out ulong evId) ? (object)EventModuleController.GetEvent(evId) : throw new NotImplementedException();
                    }
                    catch
                    {
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
                    }

                    break;
                case Type _ when type == typeof(TriggerType):
                    break;
                default:
                    break;
            }

            return null;
        }
    }
}