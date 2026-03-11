using Intraverse.Common.Services;
using System;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif
using static Intraverse.GraphEditor.Common.GraphObjectConverter;

namespace Intraverse.GraphEditor.Common.Converter
{
    public class IntConverterModule : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(int)) return false;

            switch (from)
            {
                case Type _ when typeof(float).IsAssignableFrom(from):
                case Type _ when typeof(double).IsAssignableFrom(from):
                case Type _ when typeof(bool).IsAssignableFrom(from):
                    return true;
                default:
                    return false;
            }
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                float f => (int)f,
                double d => (int)d,
                bool b => b ? 1 : 0,
                _ => 0,
            };
        }
    }

    public class FloatConverterModule : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(float)) return false;

            switch (from)
            {
                case Type _ when typeof(int).IsAssignableFrom(from):
                case Type _ when typeof(bool).IsAssignableFrom(from):
                case Type _ when typeof(double).IsAssignableFrom(from):
                    return true;
                default:
                    return false;
            }
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                int i => (float)i,
                double d => (float)d,
                bool b => b ? 1 : 0,
                _ => 0f
            };
        }
    }

    public class Vector2ConverterModule : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(Vector2)) return false;

            switch (from)
            {
                case Type _ when typeof(Vector3).IsAssignableFrom(from):
                case Type _ when typeof(Vector4).IsAssignableFrom(from):
                case Type _ when typeof(Quaternion).IsAssignableFrom(from):
                case Type _ when typeof(Color).IsAssignableFrom(from):
                    return true;
                default:
                    return false;
            }
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                Vector3 v3 => (Vector2)v3,
                Vector4 v4 => (Vector2)v4,
                Quaternion q => new Vector2(q.x, q.y),
                Color c => new Vector2(c.r, c.g),
                _ => Vector2.zero,
            };
        }
    }

    public class Vector3ConverterModule : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(Vector3)) return false;

            switch (from)
            {
                case Type _ when typeof(Vector2).IsAssignableFrom(from):
                case Type _ when typeof(Vector4).IsAssignableFrom(from):
                case Type _ when typeof(Quaternion).IsAssignableFrom(from):
                case Type _ when typeof(Color).IsAssignableFrom(from):
                    return true;
                default:
                    return false;
            }
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                Vector2 v2 => (Vector3)v2,
                Vector4 v4 => (Vector3)v4,
                Quaternion q => q.eulerAngles,
                Color c => new Vector3(c.r, c.g, c.b),
                _ => Vector3.zero,
            };
        }
    }

    public class Vector4ConverterModule : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(Vector4)) return false;

            switch (from)
            {
                case Type _ when typeof(Vector2).IsAssignableFrom(from):
                case Type _ when typeof(Vector3).IsAssignableFrom(from):
                case Type _ when typeof(Quaternion).IsAssignableFrom(from):
                case Type _ when typeof(Color).IsAssignableFrom(from):
                    return true;
                default:
                    return false;
            }
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                Vector2 v2 => (Vector4)v2,
                Vector3 v3 => (Vector4)v3,
                Quaternion q => new Vector4(q.x, q.y, q.z, q.w),
                Color c => new Vector4(c.r, c.g, c.b, c.a),
                _ => Vector4.zero,
            };
        }
    }

    public class QuaternionConverterModule : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(Quaternion)) return false;

            switch (from)
            {
                case Type _ when typeof(Vector2).IsAssignableFrom(from):
                case Type _ when typeof(Vector3).IsAssignableFrom(from):
                case Type _ when typeof(Vector4).IsAssignableFrom(from):
                    return true;
                default:
                    return false;
            }
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                Vector2 v2 => Quaternion.Euler(v2),
                Vector3 v3 => Quaternion.Euler(v3),
                Vector4 v4 => new Quaternion(v4.x, v4.y, v4.z, v4.w),
                _ => Quaternion.identity,
            };
        }
    }

    public class ColorConverterModule : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(Color)) return false;

            switch (from)
            {
                case Type _ when typeof(Vector2).IsAssignableFrom(from):
                case Type _ when typeof(Vector3).IsAssignableFrom(from):
                case Type _ when typeof(Vector4).IsAssignableFrom(from):
                    return true;
                default:
                    return false;
            }
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                Vector2 v2 => new Color(v2.x, v2.y, 0),
                Vector3 v3 => new Color(v3.x, v3.y, v3.z),
                Vector4 v4 => new Color(v4.x, v4.y, v4.z, v4.w),
                _ => Color.black,
            };
        }
    }

    public class BoolConverterModule : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(bool)) return false;

            switch (from)
            {
                case Type _ when typeof(int).IsAssignableFrom(from):
                case Type _ when typeof(float).IsAssignableFrom(from):
                case Type _ when typeof(double).IsAssignableFrom(from):
                    return true;
                default:
                    return false;
            }
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                int i => i == 1,
                float f => f == 1f,
                double d => d == 1,
                _ => false,
            };
        }
    }

    public class FileConverterModule : GraphObjectConverterModule
    {
        private IFilesService filesService;

        public FileConverterModule(IFilesService filesService)
        {
            this.filesService = filesService;
        }

        public override bool CanHandle(Type from, Type to)
        {
            if (to != typeof(IFile)) return false;

            return from switch
            {
                Type _ when typeof(string).IsAssignableFrom(from) => true,
                _ => false,
            };
        }

        public override object TryConvert(object value)
        {
            return value switch
            {
                string s => this.filesService.GetFile(s),
                _ => false,
            };
        }
    }
}
