using System;
using System.Globalization;
using System.Linq;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.Common.Serialization
{
    public class BaseObjectSerializerModule : ObjectSerializerModule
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
                    return true;
                default:
                    break;
            }

            return false;
        }

        public override void Serialize(object obj, out string res)
        {
            res = obj switch
            {
                string or int or uint or ulong or bool => obj.ToString(),
                float f => f.ToString("F3", this.culture),
                Vector2 vec2 => vec2.x.ToString(this.culture) + ";" + vec2.y.ToString(this.culture),
                Vector3 vec3 => vec3.x.ToString(this.culture) + ";" + vec3.y.ToString(this.culture) + ";" + vec3.z.ToString(this.culture),
                Vector4 vec4 => vec4.x.ToString(this.culture) + ";" + vec4.y.ToString(this.culture) + ";" + vec4.z.ToString(this.culture) + ";" + vec4.w.ToString(this.culture),
                Quaternion q => q.x.ToString(this.culture) + ";" + q.y.ToString(this.culture) + ";" + q.z.ToString(this.culture) + ";" + q.w.ToString(this.culture),
                Color c => c.r.ToString(this.culture) + ";" + c.g.ToString(this.culture) + ";" + c.b.ToString(this.culture) + ";" + c.a.ToString(this.culture),
                _ => string.Empty,
            };
            return;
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
                    else
                        return 0;

                    if (int.TryParse(serializedData, out int result))
                        return result;
                    else
                        return 0;

                case Type _ when type == typeof(uint):
                    if (!string.IsNullOrEmpty(serializedData))
                        serializedData = serializedData.Split(",").FirstOrDefault().Split(".").FirstOrDefault();
                    else
                        return (uint)0;

                    if (uint.TryParse(serializedData, out uint r))
                        return r;
                    else
                        return (uint)0;

                case Type _ when type == typeof(ulong):

                    if (ulong.TryParse(serializedData, out ulong ul))
                        return ul;
                    else
                        return (ulong)0;

                case Type _ when type == typeof(float):

                    if (float.TryParse(serializedData, NumberStyles.Number, this.culture, out float f))
                        return f;
                    else
                        return 0f;

                case Type _ when type == typeof(bool):

                    if (bool.TryParse(serializedData, out bool b))
                        return b;
                    else
                        return false;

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
#if UNITY_REFERENCES
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
#endif
                        return Vector2.zero;
                    }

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
#if UNITY_REFERENCES
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
#endif
                        return Vector3.zero;
                    }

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
#if UNITY_REFERENCES
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
#endif
                        return Vector4.zero;
                    }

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
#if UNITY_REFERENCES
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
#endif
                        return Quaternion.identity;
                    }

                case Type _ when type == typeof(Color):

                    if (string.IsNullOrEmpty(serializedData))
                        return new Color();

                    try
                    {
                        string[] data = serializedData.Split(";");
                        return new Color(float.Parse(data[0], this.culture), float.Parse(data[1], this.culture), float.Parse(data[2], this.culture), float.Parse(data[3], this.culture));
                    }
                    catch
                    {
#if UNITY_REFERENCES
                        Debug.LogError("Impossible to deserialize " + type.ToString() + " from " + serializedData);
#endif
                        return default(Color);
                    }

                default:
                    break;
            }

            return null;
        }
    }
}
